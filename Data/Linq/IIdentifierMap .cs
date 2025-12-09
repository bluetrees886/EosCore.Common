using EosCore.Common.Data.Linq.Expressions;
using EosCore.Common.Data.Mapping;
using EosCore.Common.Data.SqlBuilder.Expressions;
using System;
using System.Collections;
using System.Collections.Concurrent;
using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EosCore.Common.Data.Linq
{
    /// <summary>
    /// 标识符映射表
    /// </summary>
    internal interface IIdentifierMap
    {
        /// <summary>
        /// 检索成员标识符映射表
        /// </summary>
        /// <param name="name">成员名称</param>
        /// <returns></returns>
        IIdentifierMap GetMember(string name);
        /// <summary>
        /// 获取标识符映射表的偏移量和名称
        /// </summary>
        /// <returns></returns>
        (int Offset, string Name) Inspect();
    }
    class EntityMap : IIdentifierMap, IEntityMapping
    {
        private int _offset;
        private string _name;
        private IEntityMapping _entityMapping;

        public string FullDataName => _entityMapping.FullDataName;

        //public IEnumerable<ForeignKey> ForeignKeys => _entityMapping.ForeignKeys;

        public IEnumerable<string> PrimaryKeys => _entityMapping.PrimaryKeys;
        public IEnumerable<string> ComputedColumns => _entityMapping.ComputedColumns;

        public IIdentifierMap GetMember(string name) => new SimpleMap(_offset, GetColumn(name).DataName);

        public (int Offset, string Name) Inspect() => (_offset, _name);

        public IEnumerable<string> GetForeignKeys(string mainName) => _entityMapping.GetForeignKeys(mainName);

        public IColumnMapping GetColumn(string name) => _entityMapping.GetColumn(name);

        public string DataName { get => _entityMapping.DataName; }
        public string? DataSchema { get => _entityMapping.DataSchema; }
        public EntityMap(IEntityMapping entityMapping, int offset)
            : this(entityMapping, offset, string.Empty)
        {
        }
        public EntityMap(IEntityMapping entityMapping, int offset, string name)
        {
            _entityMapping = entityMapping;
            _offset = offset;
            _name = name;
        }
    }
    class SimpleMap : IIdentifierMap
    {
        private int _offset;
        private string _name;
        public SimpleMap(int offset, string name)
        {
            _offset = offset;
            _name = name;
        }

        public (int Offset, string Name) Inspect() => (_offset, _name);
        public IIdentifierMap GetMember(string name) => new SimpleMap(_offset, name);
    }
    class AnyMap : SimpleMap, IIdentifierMap
    {
        private static ConcurrentDictionary<int, AnyMap> _items = new ConcurrentDictionary<int, AnyMap>();
        public static AnyMap Offset(int value)
        {
            return _items.GetOrAdd(value, (key) => new AnyMap(key));
        }
        public AnyMap(int offset) : base(offset, string.Empty)
        {
        }
    }
    class MemberMap : IIdentifierMap, IDictionary<string, IIdentifierMap>
    {
        private int _offset;
        private string _name;
        private Dictionary<string, IIdentifierMap> items;

        public ICollection<string> Keys => ((IDictionary<string, IIdentifierMap>)items).Keys;

        public ICollection<IIdentifierMap> Values => ((IDictionary<string, IIdentifierMap>)items).Values;

        public int Count => ((ICollection<KeyValuePair<string, IIdentifierMap>>)items).Count;

        public bool IsReadOnly => ((ICollection<KeyValuePair<string, IIdentifierMap>>)items).IsReadOnly;

        public MemberMap(int offset, string name)
        {
            items = new Dictionary<string, IIdentifierMap>();
            _offset = offset;
            _name = name;
        }
        public bool ExactContains(string name) => ContainsKey(name);
        public IIdentifierMap GetMember(string name)
        {
            if (items.TryGetValue(name, out IIdentifierMap? child))
                return child;
            return new SimpleMap(_offset, name);
        }
        public void SetMember(string? name, IIdentifierMap map)
        {
            if (name != null)
                items[name] = map;
        }

        public (int Offset, string Name) Inspect() => (_offset, _name);

        public void Add(string key, IIdentifierMap value)
        {
            ((IDictionary<string, IIdentifierMap>)items).Add(key, value);
        }

        public bool ContainsKey(string key)
        {
            return ((IDictionary<string, IIdentifierMap>)items).ContainsKey(key);
        }

        public bool Remove(string key)
        {
            return ((IDictionary<string, IIdentifierMap>)items).Remove(key);
        }

        public bool TryGetValue(string key, [MaybeNullWhen(false)] out IIdentifierMap value)
        {
            return ((IDictionary<string, IIdentifierMap>)items).TryGetValue(key, out value);
        }

        public void Add(KeyValuePair<string, IIdentifierMap> item)
        {
            ((ICollection<KeyValuePair<string, IIdentifierMap>>)items).Add(item);
        }

        public void Clear()
        {
            ((ICollection<KeyValuePair<string, IIdentifierMap>>)items).Clear();
        }

        public bool Contains(KeyValuePair<string, IIdentifierMap> item)
        {
            return ((ICollection<KeyValuePair<string, IIdentifierMap>>)items).Contains(item);
        }

        public void CopyTo(KeyValuePair<string, IIdentifierMap>[] array, int arrayIndex)
        {
            ((ICollection<KeyValuePair<string, IIdentifierMap>>)items).CopyTo(array, arrayIndex);
        }

        public bool Remove(KeyValuePair<string, IIdentifierMap> item)
        {
            return ((ICollection<KeyValuePair<string, IIdentifierMap>>)items).Remove(item);
        }

        public IEnumerator<KeyValuePair<string, IIdentifierMap>> GetEnumerator()
        {
            return ((IEnumerable<KeyValuePair<string, IIdentifierMap>>)items).GetEnumerator();
        }

        IEnumerator IEnumerable.GetEnumerator()
        {
            return ((IEnumerable)items).GetEnumerator();
        }

        public IIdentifierMap this[string name] { get => GetMember(name); set => SetMember(name, value); }
    }
    static class ISqlExpressionExtentions
    {
        private static void _offset(ISqlConstraintExpression exp, int value)
        {
            exp.Offset = value;
        }
        private static ISqlExpression _name(ISqlExpression expression, string? name)
        {
            if (expression is ISqlNameExpression nameExpression)
            {
                nameExpression.Name = name;
                return nameExpression;
            }
            return expression;
        }
        //[return: NotNullIfNotNull(nameof(expression))]
        //private static ISqlExpression? _unproxy(ISqlExpression? expression)
        //{
        //    ISqlExpression? inner = expression;
        //    while (inner is ISqlExpressionProxy proxy)
        //        inner = proxy.GetInner();
        //    return inner;
        //}
        private static ISqlExpression? _unnamed(ISqlExpression expression)
        {
            ISqlExpression? node = expression;
            while (node != null)
            {
                if (node is ISqlNamedExpression namedExpression)
                {
                    node = namedExpression.Expression;
                }
                else
                    return node;
            }
            return node;
        }
        private static string? _getName(ISqlExpression expression)
        {
            if (expression is ISqlNameExpression nameExpression)
                return nameExpression.Name;
            return string.Empty;
        }
        private static ISqlExpression _topInheritance(ISqlExpression expression)
        {
            ISqlExpression node = expression;
            while (true)
            {
                if (node is IInheritedExpression inheritedExpression &&
                    inheritedExpression.Parent != null)
                    node = inheritedExpression.Parent;
                else
                    return node;
            }
        }

        private static IEnumerable<ISqlExpression> _listInheritance(ISqlExpression? expression)
        {
            ISqlExpression? node = expression;
            while (node != null)
            {
                yield return node;
                if (node is IInheritedExpression inheritedExpression)
                    node = inheritedExpression.Parent;
                else
                    break;
            }
        }
        public static ISqlExpression Top(this ISqlExpression expression) => _topInheritance(expression);
        public static string? GetName(this ISqlExpression expression) => _getName(expression);
        /// <summary>
        /// 树形结构表达式从顶级开始检索出最匹配的标识符映射表
        /// </summary>
        /// <param name="expression">表达式</param>
        /// <param name="map">标识符映射表</param>
        /// <returns></returns>
        public static IIdentifierMap Explore(this ISqlExpression expression, IIdentifierMap map)
        {
            var list = _listInheritance(_unnamed(expression)).Reverse();
            foreach (var item in list)
            {
                if (item is ISqlNameExpression nameExpression &&
                    nameExpression.Name != null)
                {
                    map = map.GetMember(nameExpression.Name);
                }
                else
                {
                    return map;
                }
            }
            return map;
        }
        /// <summary>
        /// 以标识符映射表为参考构造树形结构表达式标识符映射表
        /// </summary>
        /// <param name="expression">表达式</param>
        /// <param name="map">标识符映射表</param>
        /// <param name="offset">标识符映射表偏移量</param>
        /// <param name="name">标识符映射表名称</param>
        /// <returns></returns>
        public static IIdentifierMap Map(this ISqlExpression expression, IIdentifierMap map, int offset, string name)
        {
            var items = _unnamed(expression);
            if (items is IEnumerable<ISqlExpression> enumerable)
            {
                var result = new MemberMap(offset, name);
                foreach (var item in enumerable)
                {
                    if (item is ISqlNameExpression nameExpression &&
                       nameExpression.Name != null)
                    {
                        result[nameExpression.Name] = item.Map(map, offset, nameExpression.Name);
                    }
                }
                return result;
            }
            else
            {
                return expression.Explore(map);
            }
        }
        public static IIdentifierMap Map(this ISqlExpression expression, int offset)
        {
            if (_unnamed(expression) is IEntityMapping map)
                return new EntityMap(map, offset);
            return AnyMap.Offset(offset);
        }
        public static void ConfirmOffset(this ISqlExpression exp, IIdentifierMap map)
        {
            foreach (var part in exp.AllParts())
            {
                if (part is ISqlConstraintExpression constraintExp)
                {
                    var ret = part.Explore(map).Inspect();
                    _offset(constraintExp, ret.Offset);
                    _name(constraintExp, ret.Name);
                }
            }
        }
    }
}
