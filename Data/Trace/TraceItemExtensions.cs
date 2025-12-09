using EosCore.Common.Data.Exceptions;
using EosCore.Common.Data.Linq;
using EosCore.Common.Data.Mapping;
using EosCore.Common.Data.SqlBuilder.Expressions;
using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Xml.Linq;

namespace EosCore.Common.Data.Trace
{
    using ObjectMemberSet = IDictionary<string, object?>;
    using ObjectMembers = IEnumerable<KeyValuePair<string, object?>>;
    public static class TraceItemExtensions
    {
        public static ITraceItem ForInsert<T>(this T instance)
            where T : class
        {
            return new TraceItem<T>(instance, TraceState.Insert);
        }
        public static ITraceItem ForUpdate<T>(this T instance)
            where T : class
        {
            return new TraceItem<T>(instance, TraceState.Update);
        }
        public static ITraceItem ForInsert(this ObjectMemberSet instance, string name)
        {
            return new DictionaryTraceItem(name, instance, TraceState.Insert);
        }
        public static ITraceItem ForUpdate(this ObjectMemberSet instance, string name)
        {
            return new DictionaryTraceItem(name, instance, TraceState.Update);
        }
        public static IEnumerable<ITraceItem> ForInsert<T>(this IEnumerable<T> instances)
            where T : class
        {
            foreach (var item in instances)
                yield return ForInsert(item);
        }
        public static IEnumerable<ITraceItem> ForUpdate<T>(this IEnumerable<T> instances)
            where T : class
        {
            foreach (var item in instances)
                yield return ForUpdate(item);
        }
        public static IEnumerable<ITraceItem> ForInsert(this IEnumerable<ObjectMemberSet> instances, string name)
        {
            foreach (var item in instances)
                yield return ForInsert(item, name);
        }
        public static IEnumerable<ITraceItem> ForUpdate(this IEnumerable<ObjectMemberSet> instances, string name)
        {
            foreach (var item in instances)
                yield return ForUpdate(item, name);
        }
        public static ITraceItem DynamicForInsert(this object instance, string name)
        {
            return new DynamicTraceItem(name, instance, TraceState.Insert);
        }
        public static ITraceItem DynamicForUpdate(this object instance, string name)
        {
            return new DynamicTraceItem(name, instance, TraceState.Update);
        }
        public static ITraceItem Link(this ITraceItem instane, ITraceItem link)
        {
            instane.AddLink(link);
            return instane;
        }
        public static ITraceItem Link(this ITraceItem instane, params ITraceItem[] links)
        {
            instane.AddLinks(links);
            return instane;
        }
        private static object? _getExpressionValue(object? value) => value;
        private static IEnumerable<(string DataName, object? Value)> _selectInsertValue(IEnumerable<(IColumnMapping Column, object? NewValue)> items)
        {
            foreach(var item in items)
            {
                if (!item.Column.IsReadOnly)
                {
                    object? value;
                    if (item.NewValue != null)
                        yield return (item.Column.DataName, Value: _getExpressionValue(item.NewValue));
                    else if ((value = item.Column.DefaultValue) != null)
                        yield return (item.Column.DataName, Value: _getExpressionValue(value));
                    else if ((value = item.Column.AutoValue) != null)
                        yield return (item.Column.DataName, Value: _getExpressionValue(value));
                }
            }
        }
        private static IEnumerable<(string DataName, object? Value)> _selectUpdateValue(IEnumerable<(IColumnMapping Column, object? NewValue)> items)
        {
            foreach (var item in items)
            {
                if (!item.Column.IsReadOnly && !item.Column.IsPrimaryKey)
                {
                    object? value;
                    if (item.NewValue != null)
                        yield return (item.Column.DataName, Value: _getExpressionValue(item.NewValue));
                    else if ((value = item.Column.AutoValue) != null)
                        yield return (item.Column.DataName, Value: _getExpressionValue(value));
                }
            }
        }
        private static IEnumerable<SqlExpression> _doBuildInsert(ITraceItem item, IDataMapping mapping, ISysVariables variables, ISqlExpressionResultList results)
        {
            var diff = item.Target.GetCurrent();
            if (diff.Modifies.Any())
            {
                var entityMapping = mapping.GetEntity(item.Name);
                var values = _selectInsertValue(diff.Modifies.Select(iit => (Column: entityMapping.GetColumn(iit.Name), iit.NewValue))).ToArray();
                if (values.Any())
                {
                    var exp = SqlExpression
                        .Insert(entityMapping.FullDataName)
                        .SetValue(values);
                    yield return exp;
                    IColumnMapping? identity = null;
                    ISqlExpression? vexp = null;
                    //20250427 lucun 目前只实现自增主键列直接返回
                    foreach (var key in entityMapping.PrimaryKeys)
                    {
                        var col = entityMapping.GetColumn(key);
                        if (col != null && col.IsIdentity)
                        {
                            identity = col;
                            var dbType = col.DbType;
                            if (string.IsNullOrEmpty(dbType))
                            {
                                var type = item.Target.GetMemberType(col.Name);
                                dbType = SqlExpressionDbTypes.GetSqlType(type);
                            }
                            var dexp = SqlExpression.Declare(variables.New(), dbType ?? SqlExpressionDbTypes.BigInt, SysIdentifierExpression.Identity);
                            vexp = SqlExpression.Query(variables.Current);
                            yield return dexp;
                            var selexp = new SelectExpression(null, null, SqlExpression.Named(key, vexp));
                            var result = results.Add(selexp, key);
                            //设置一下Sql变量值，用于后续生成Links的语句，这里需要使用selexp语句获取最终值，但在直接拼装语句时需要使用vexp
                            //否则会变成SELECT @var0 AS "Id"
                            item.Target[key] = result.Mask(vexp);
                            yield return selexp;
                        }
                    }
                    //20250427 lucun 若自增主键列不为空，则试图返回计算列、默认值列。
                    if (identity != null && vexp != null)
                    {
                        var computeds = entityMapping.ComputedColumns.Where(c => c != identity.Name);
                        if (computeds.Any())
                        {
                            var columns = computeds.Select(c => entityMapping.GetColumn(c)).ToArray();

                            var selexp = SqlExpression.TableSource(entityMapping.FullDataName)
                                .Select(columns.Select(c => SqlExpression.Named(c.Name, SqlExpression.Identifier(c.DataName))).ToArray())
                                .Where(SqlOperator.Equal, SqlExpression.Identifier(identity.DataName), vexp);
                            var result = results.Add(selexp, columns.Select(c => c.Name).ToArray());
                            foreach (var col in columns)
                            {
                                var key = col.Name;
                                //设置一下Sql变量值，用于后续生成Links的语句
                                item.Target[key] = result;
                            }
                            yield return selexp;
                        }
                    }
                }
            }
        }
        private static IEnumerable<SqlExpression> _doBuildUpdate(ITraceItem item, IDataMapping mapping, ISysVariables variables, ISqlExpressionResultList results)
        {
            var diff = item.Target.GetDifference();
            if (diff.Inserts.Any() || diff.Modifies.Any() || diff.Removes.Any())
            {
                var entityMapping = mapping.GetEntity(item.Name);
                var values = _selectUpdateValue(diff.All.Select(iit => (Column: entityMapping.GetColumn(iit.Name), iit.NewValue))).ToArray();
                if (values.Any())
                {
                    yield return SqlExpression
                        .Update(entityMapping.FullDataName)
                        .Where(SqlOperator.Equal, entityMapping.PrimaryKeys.Select(iit => (entityMapping.GetColumn(iit).DataName, _getExpressionValue(item.Target[iit]))).ToArray())
                        .SetValue(values);
                }
            }
        }
        private static IEnumerable<SqlExpression> _doBuild(ITraceItem item, IDataMapping mapping, ISysVariables variables, ISqlExpressionResultList results)
        {
            if (item.State == TraceState.Insert)
            {
                var express = _doBuildInsert(item, mapping, variables, results);
                express = express.Concat(_doBuildLinks(item, item.Links, mapping, variables, results));
                return express;
            }
            else if (item.State == TraceState.Update)
            {
                var express = _doBuildUpdate(item, mapping, variables, results);
                express = express.Concat(_doBuildLinks(item, item.Links, mapping, variables, results));
                return express;
            }
            else
            {
                return Enumerable.Empty<SqlExpression>();
            }
        }
        private static IEnumerable<SqlExpression> _doBuildLinks(ITraceItem main, IEnumerable<ITraceItem> links, IDataMapping mapping, ISysVariables variables, ISqlExpressionResultList results)
        {
            var mainMap = mapping.GetEntity(main.Name);
            var keys = mainMap.PrimaryKeys.Select(k => main.Target[k]).ToArray();
            foreach (var link in links)
            {
                var linkMap = mapping.GetEntity(link.Name);
                var fkeys = linkMap.GetForeignKeys(main.Name).ToArray();
                if (keys.Length != fkeys.Length)
                    throw new DataMappingException($"The number of {main.Name}'s keys does not equal the number of {link.Name}'s foreign keys");
                for (int i = 0; i < fkeys.Length; i++)
                {
                    var fkey = fkeys[i];
                    link.Target[fkey] = keys[i];
                }
                foreach (var it in _doBuild(link, mapping, variables, results))
                    yield return it;
            }
        }
        private static ObjectMemberSet _getMemberValues(object value)
        {
            return new Dictionary<string, object?>(Dynamic.DynamicInvoker.GetAllMembers(value));
        }
        private static void _doConcretize(ITraceItem item, IDataMapping mapping)
        {
            foreach (var key in item.Target.Keys)
            {
                if (item.Target[key] is ISqlExpressionResult rexp)
                {
                    if (rexp.TryGet(key, out var result))
                        item.Target.Update(key, result);
                }
            }
            _doLinksConcretize(item, item.Links, mapping);
        }
        private static void _doLinksConcretize(ITraceItem main, IEnumerable<ITraceItem> links, IDataMapping mapping)
        {
            foreach (var link in links)
            {
                _doConcretize(link, mapping);
            }
        }

        public static ITraceItem Concretize(this ITraceItem item, IDataMapping mapping)
        {
            _doConcretize(item, mapping);
            return item;
        }
        public static IEnumerable<SqlExpression> Build(this ITraceItem item, IDataMapping mapping, ISysVariables variables, ISqlExpressionResultList results)
        {
            return _doBuild(item, mapping, variables, results);
        }
        public static SqlExpression BuildBlock(this ITraceItem item, IDataMapping mapping)
        {
            var express = _doBuild(item, mapping, SysVariables.Default(), ISqlExpressionResultList.Empty());
            return SqlExpression.Block(express.ToArray());
        }
    }
}
