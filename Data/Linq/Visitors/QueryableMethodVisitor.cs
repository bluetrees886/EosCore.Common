using EosCore.Common.Async;
using EosCore.Common.Data.Linq.Expressions;
using EosCore.Common.Data.SqlBuilder.Expressions;
using Microsoft.VisualBasic;
using System;
using System.Collections;
using System.Collections.Generic;
using System.ComponentModel.Design;
using System.Diagnostics.CodeAnalysis;
using System.Linq;
using System.Linq.Expressions;
using System.Reflection;
using System.Reflection.Metadata;
using System.Reflection.Metadata.Ecma335;
using System.Runtime.CompilerServices;
using System.Text;
using System.Threading;
using System.Threading.Tasks;

namespace EosCore.Common.Data.Linq.Visitors
{
    //using CallMethod = Func<QueryableMethodVisitor, string, MethodCallExpression, ISqlExpression[], ISqlExpression>;
    internal class QueryableMethodVisitor : ObjectMethodVisitor
    {
        private bool _isDefaultIfEmptyFunc(ISqlExpression? sql)
        {
            if (sql is FuncProxyExpression proxyFunc)
                return proxyFunc.Name == nameof(DefaultIfEmpty);
            if (sql is ISqlExpressionProxy proxySql)
                return _isDefaultIfEmptyFunc(proxySql.GetInner());
            if(sql is FuncExpression func)
                return func.Name == nameof(DefaultIfEmpty); 
            return false;
        }
        private JoinType _getJoinType(ISqlExpression left, ISqlExpression right)
        {
            if (_isDefaultIfEmptyFunc(left))
            {
                if(_isDefaultIfEmptyFunc(right))
                    return JoinType.Full;
                return JoinType.Right;
            }
            if (_isDefaultIfEmptyFunc(right))
                return JoinType.Left;
            return JoinType.Inner;
        }
        private bool _isSameName(ISqlExpression? sql1, ISqlExpression sql2)
        {
            if(sql1 is ISqlNameExpression named1 && sql2 is ISqlNameExpression named2)
                return named1.Name == named2.Name;
            return false;
        }
        private JoinResult? _findJoin(IEnumerable<JoinResult> joins, ISqlExpression expression)
        {
            ISqlExpression exp = expression.Unproxy();
            foreach (JoinResult join in joins)
            {
                if (join.Field.Expand().Any(field => _isSameName(field?.Unproxy(), exp)))
                    return join;
            }
            return default;
        }
        private JoinResult? _confirmJoinResult(GroupJoinProxyExpression groupJoin, ISqlExpression collection)
        {
            var joinResult = _findJoin(groupJoin.JoinResults, collection);
            if (joinResult != null)
            {
                ///由于在<see cref="Join(MethodCallExpression, ISqlExpression[])"/> 
                ///和 <see cref="GroupJoin(MethodCallExpression, ISqlExpression[])"/>
                ///已部分处理了左右连接问题，如此处没有标记DefaultIfEmpty则无需处理
                if (_isDefaultIfEmptyFunc(collection))
                {
                    var joinOffset = joinResult.Offset;
                    var sourceJoin = joinResult.Left;

                    if (_isDefaultIfEmptyFunc(sourceJoin))
                    {
                        groupJoin.ChangeJoinType(joinOffset, JoinType.Full);
                    }
                    else
                    {
                        groupJoin.ChangeJoinType(joinOffset, JoinType.Left);
                    }
                }
            }
            return joinResult;
        }
        protected int nameIndex = 0;
        protected virtual string getName(string prefix) => $"{prefix}{nameIndex++}";
        protected virtual ISqlExpression buildAggregateExpression(ISqlExpression expression, SqlOperator sqlOperator, ISqlExpression[] args, [CallerMemberName] string namePrefix = "")
        {
            if (args.Length > 1)
            {
                return SqlExpression.Select(expression, SqlExpression.Func(sqlOperator, args[1]));
            }
            else if (expression is SelectExpression selectExp)
            {
                ISqlExpression? fieldExp;
                if ((fieldExp = selectExp.Fields.FirstOrDefault()) != null)
                {
                    if (fieldExp is ISqlNameExpression nameExp && !string.IsNullOrEmpty(nameExp.Name))
                    {
                        fieldExp = SqlExpression.Identifier(nameExp.Name);
                    }
                    else
                    {
                        var name = getName(namePrefix);
                        selectExp.SetFields(selectExp.Fields.Skip(1).Prepend(SqlExpression.Named(name, fieldExp)));
                        fieldExp = SqlExpression.Identifier(name);
                    }
                    return SqlExpression.Select(expression, SqlExpression.Func(sqlOperator, fieldExp));
                }
            }
            return expression.Take(1m);
        }
        protected virtual IEnumerable<ISqlExpression> cuttingOutFields(IEnumerable<ISqlExpression> source, IEnumerable<ISqlExpression> fields)
        {
            Dictionary<string, ISqlExpression> map = new Dictionary<string, ISqlExpression>();
            foreach (var field in source)
            {
                if (field is ISqlNamedExpression namedExp &&
                    !string.IsNullOrEmpty(namedExp.Name) &&
                    namedExp.Expression != null)
                    map[namedExp.Name] = namedExp.Expression;
            }
            foreach (var field in fields)
            {
                if (field is ISqlNamedExpression namedExp &&
                    namedExp.Expression is ISqlNameExpression nameExp1)
                {
                    if (!string.IsNullOrEmpty(nameExp1.Name) &&
                        map.TryGetValue(nameExp1.Name, out ISqlExpression? sourceField))
                    {
                        yield return SqlExpression.Named(namedExp.Name, sourceField);
                    }
                    else
                    {
                        yield return field;
                    }
                }
                else if (field is ISqlNameExpression nameExp2 && nameExp2.Name != null)
                {
                    if (map.TryGetValue(nameExp2.Name, out ISqlExpression? sourceField))
                    {
                        yield return SqlExpression.Named(nameExp2.Name, sourceField);
                    }
                    else
                    {
                        yield return field;
                    }
                }
                else
                {
                    yield return field;
                }
            }
        }
        [return: NotNullIfNotNull(nameof(node))]
        protected virtual Expression? unshell(Expression? node)
        {
            while (node is UnaryExpression unary)
                node = unary.Operand;
            return node;
        }
        protected IIdentifierMap getParameterMap(string?[] names, int offset, params IIdentifierMap[] items)
        {
            int len = Math.Min(items.Length, names.Length);
            if (len > 0)
            {
                var map = new MemberMap(offset, string.Empty);
                for (var i = 0; i < len; i++)
                {
                    var name = names[i];
                    if (name != null)
                        map[name] = items[i];
                }
                return map;
            }
            return AnyMap.Offset(offset);
        }
        protected IIdentifierMap getParameterMap(LambdaExpression? node, int offset, params IIdentifierMap[] items)
        {
            if (node != null)
            {
                var names = node.Parameters.Take(items.Length).Select(p => p.Name).ToArray();
                return getParameterMap(names, offset, items);
            }
            return AnyMap.Offset(offset);
        }
        protected virtual GroupJoinProxyExpression propareJoin(MethodCallExpression node, JoinResultSource source, params ISqlExpression[] args)
        {
            GroupJoinProxyExpression groupJoin;
            var left = args[0];
            var right = args[1];
            int leftOffset;
            IIdentifierMap leftMap;
            if (left is GroupJoinProxyExpression group)
            {
                groupJoin = group;
                leftOffset = groupJoin.Count - 1;
                var result = groupJoin.CurrentResult;
                leftMap = result?.FieldMap ?? left.Map(leftOffset);
            }
            else
            {
                groupJoin = new GroupJoinProxyExpression(left);
                leftOffset = 0;
                leftMap = left.Map(leftOffset);
            }

            int rightOffset = leftOffset + 1;
            IIdentifierMap rightMap = right.Map(rightOffset);

            var resultNode = unshell(node.Arguments.LastOrDefault()) as LambdaExpression;
            //string?[] paraNames = new string?[] { args[2].Top().GetName(), args[3].Top().GetName() };
            var paraMap = getParameterMap(resultNode, rightOffset, leftMap, rightMap);

            args[2].ConfirmOffset(paraMap);
            args[3].ConfirmOffset(paraMap);

            var resultExp = args[4];
            groupJoin.AddJoinResult(new JoinResult(left, right, resultExp, paraMap, rightOffset, source));
            return groupJoin;
        }
        protected virtual ISqlExpression propareSelectMany(MethodCallExpression node, params ISqlExpression[] args)
        {
            GroupJoinProxyExpression groupJoin = (GroupJoinProxyExpression)args[0];

            var collectionExp = args[1];
            var joinResult = _confirmJoinResult(groupJoin, collectionExp);
            int offsetBase = groupJoin.Count - 1;
            IIdentifierMap sourceMap = groupJoin.CurrentResult!.FieldMap;
            IIdentifierMap resultMap = sourceMap;

            for (var i = 1; i < node.Arguments.Count - 1; i++)
            {
                var nodeArg = unshell(node.Arguments[i]) as LambdaExpression;
                var arg = args[i].Unproxy();
                var innerParaMap = getParameterMap(nodeArg, offsetBase, resultMap);
                resultMap = arg.Map(innerParaMap, offsetBase, string.Empty);
            }

            var resultNode = unshell(node.Arguments.Last()) as LambdaExpression;
            var paraMap = getParameterMap(resultNode, offsetBase, sourceMap, resultMap);

            var resultExp = args.Last();

            groupJoin.AddJoinResult(new JoinResult(collectionExp, null, resultExp, paraMap, offsetBase, JoinResultSource.SelectMany));
            return groupJoin;
        }
        protected virtual ISqlExpression selectGroupBy(MethodCallExpression node, GroupByProxyExpression source, ISqlExpression field)
        {
            var exp = source.Expression;
            exp.SetFields(cuttingOutFields(exp.Fields, field.Expand()).ToArray());
            return exp;
        }
        protected virtual ISqlExpression selectGroupJoin(MethodCallExpression node, GroupJoinProxyExpression source, ISqlExpression field)
        {
            if (field is ParameterIdentifierExpression)
                return selectOther(node, concretizeGroupJoin(source), field);

            var exp = source.Expression.Select();
            var result = source.CurrentResult;
            var offsetBase = source.Count - 1;
            IIdentifierMap leftMap = result?.FieldMap ?? source.Map(offsetBase);
            var resultNode = unshell(node.Arguments.LastOrDefault()) as LambdaExpression;
            //string?[] paraNames = new string?[] { field.Top().GetName() };
            var map = getParameterMap(resultNode, 0, leftMap);
            field.ConfirmOffset(map);
            exp.SetField(field);
            return exp;
        }
        protected virtual ISqlExpression selectOther(MethodCallExpression node, ISqlExpression source, ISqlExpression field)
        {
            SelectExpression exp;
            if (source is SelectExpression sel &&
                !sel.Fields.Any(f => !f.IsNullOrEmpty()))
                exp = sel;
            else
                exp = source.Select();
            exp.SetField(field);
            return exp;
        }
        protected virtual ISqlExpression propareSelect(MethodCallExpression node, params ISqlExpression[] args)
        {
            var source = args[0];
            var field = args.LastOrDefault() ?? SqlExpression.Empty;
            if (source is GroupByProxyExpression pSel)
            {
                return selectGroupBy(node, pSel, field);
            }
            else if (source is GroupJoinProxyExpression pJoin)
            {
                return selectGroupJoin(node, pJoin, field);
            }
            else
            {
                return selectOther(node, source, field);
            }
        }
        public QueryableMethodVisitor() : base()
        {
        }
        public virtual ISqlExpression Where(MethodCallExpression node, params ISqlExpression[] args)
        {
            if (args[0] is GroupByProxyExpression psel)
            {
                psel.AddHaving(args[1].Quote());
                return psel;
            }
            else
            {
                var exp = args[0].Select();
                exp.AddCondition(args[1].Quote());
                return exp;
            }
        }
        public virtual ISqlExpression Select(MethodCallExpression node, params ISqlExpression[] args)
        {
            return propareSelect(node, args);
        }
        public virtual ISqlExpression Contains(MethodCallExpression node, params ISqlExpression[] args)
        {
            return SqlExpression.In(args[1], args[0]);
        }
        public virtual ISqlExpression Union(MethodCallExpression node, params ISqlExpression[] args)
        {
            return SqlExpression.Union(UnionType.Default, args);
        }
        public virtual ISqlExpression Join(MethodCallExpression node, params ISqlExpression[] args)
        {
            var join = propareJoin(node, JoinResultSource.Join, args);
            var type = _getJoinType(args[0], args[1]);
            join.AddJoin(args[1], type)
                .AddCondition(SqlExpression.Operate(
                    SqlOperator.Equal,
                    args[2],
                    args[3]));

            return join;
        }
        public virtual ISqlExpression GroupJoin(MethodCallExpression node, params ISqlExpression[] args)
        {
            var join = propareJoin(node, JoinResultSource.GroupJoin, args);
            var type = _getJoinType(args[0], args[1]);
            join.AddJoin(args[1], type)
                .AddCondition(SqlExpression.Operate(
                    SqlOperator.Equal,
                    args[2],
                    args[3]));

            return join;
        }
        public virtual ISqlExpression DefaultIfEmpty(MethodCallExpression node, params ISqlExpression[] args)
        {
            return new FuncProxyExpression(node.Method.Name, args[0], args.Skip(1).ToArray());
            //var exp = args[0];
            //return exp;
        }
        public virtual ISqlExpression SelectMany(MethodCallExpression node, params ISqlExpression[] args)
        {
            return propareSelectMany(node, args);
        }
        public virtual ISqlExpression GroupBy(MethodCallExpression node, params ISqlExpression[] args)
        {
            var exp = args[0];
            var msel = new GroupByProxyExpression(exp);
            msel.GroupBy = SqlExpression.Group();
            msel.GroupBy.AddItem(args[1]);
            msel.AddField(SqlExpression.Named(nameof(IGrouping<string, object>.Key), args[1]));
            if (args.Length > 2)
            {
                msel.AddField(args[2]);
            }
            else
            {
                msel.AddField(SysIdentifierExpression.Any());
            }
            return msel;
        }
        public virtual ISqlExpression Distinct(MethodCallExpression node, params ISqlExpression[] args)
        {
            return args[0].Distinct();
        }
        public virtual ISqlExpression DistinctBy(MethodCallExpression node, params ISqlExpression[] args)
        {
            return args[0].Distinct();
        }
        public virtual ISqlExpression OrderBy(MethodCallExpression node, params ISqlExpression[] args)
        {
            var exp = args[0].ConfirmSelect();
            exp.OrderBy = SqlExpression.Order();
            exp.OrderBy.AddOrder(SqlExpression.OrderItem(args[1], OrderType.Asc));
            return exp;
        }
        public virtual ISqlExpression OrderByDescending(MethodCallExpression node, params ISqlExpression[] args)
        {
            var exp = args[0].ConfirmSelect();
            exp.OrderBy = SqlExpression.Order();
            exp.OrderBy.AddOrder(SqlExpression.OrderItem(args[1], OrderType.Desc));
            return exp;
        }
        public virtual ISqlExpression ThenBy(MethodCallExpression node, params ISqlExpression[] args)
        {
            var exp = args[0].ConfirmSelect();
            if (exp.OrderBy == null)
                exp.OrderBy = SqlExpression.Order();
            exp.OrderBy.AddOrder(SqlExpression.OrderItem(args[1], OrderType.Asc));
            return exp;
        }
        public virtual ISqlExpression ThenByDescending(MethodCallExpression node, params ISqlExpression[] args)
        {
            var exp = args[0].ConfirmSelect();
            if (exp.OrderBy == null)
                exp.OrderBy = SqlExpression.Order();
            exp.OrderBy.AddOrder(SqlExpression.OrderItem(args[1], OrderType.Desc));
            return exp;
        }
        public virtual ISqlExpression Take(MethodCallExpression node, params ISqlExpression[] args)
        {
            return concretizeGroupJoin(args[0]).Take(args[1]);
        }
        public virtual ISqlExpression Skip(MethodCallExpression node, params ISqlExpression[] args)
        {
            return concretizeGroupJoin(args[0]).Skip(args[1]);
        }
        public virtual ISqlExpression Any(MethodCallExpression node, params ISqlExpression[] args)
        {
            var sourceExp = confirmPredicate(concretizeGroupJoin(args[0]), args.Skip(1).Select(arg => (SqlBuilder.Expressions.BinaryExpression)arg).ToArray()).Take(1m);
            return SqlExpression.Select(sourceExp, SqlExpression.Const(true));
            //return new LazyDataAsyncProxyExpression(
            //    async (expression, accessor, cancellationToken) => await ((IAsyncEnumerable<bool>)expression.SelectDataAsync(accessor, node.Method.ReturnType, cancellationToken)).AnyAsync(cancellationToken),
            //    (expression, accessor) => ((IEnumerable<bool>)expression.SelectData(accessor, node.Method.ReturnType)).Any(),
            //    exp);
        }
        public virtual ISqlExpression All(MethodCallExpression node, params ISqlExpression[] args)
        {
            var sourceExp = confirmPredicate(concretizeGroupJoin(args[0]), SqlExpression.Operate(SqlOperator.Not, SqlExpression.Empty, args.Skip(1).FirstOrDefault() ?? SqlExpression.Empty)).Take(1m);
            var exp = SqlExpression.Select(sourceExp, SqlExpression.Const(true));
            return new LazyDataAsyncProxyExpression(
                async (expression, accessor, cancellationToken) => !await ((IAsyncEnumerable<bool>)expression.SelectDataAsync(accessor, node.Method.ReturnType, cancellationToken)).AnyAsync(cancellationToken),
                (expression, accessor) => !((IEnumerable<bool>)expression.SelectData(accessor, node.Method.ReturnType)).Any(),
                exp);
        }
        public virtual ISqlExpression Count(MethodCallExpression node, params ISqlExpression[] args)
        {
            var sourceExp = confirmPredicate(concretizeGroupJoin(args[0]), args.Skip(1).Select(arg => (SqlBuilder.Expressions.BinaryExpression)arg).ToArray());
            return SqlExpression.Select(sourceExp, SqlExpression.Func(SqlOperator.Count, SqlExpression.Const(1, true)));
            //return new LazyDataAsyncProxyExpression(
            //    async (expression, accessor, cancellationToken) => await ((IAsyncEnumerable<int>)expression.SelectDataAsync(accessor, node.Method.ReturnType, cancellationToken)).FirstOrDefaultAsync(cancellationToken),
            //    (expression, accessor) => ((IEnumerable<int>)expression.SelectData(accessor, node.Method.ReturnType)).FirstOrDefault(),
            //    exp);
        }
        public virtual ISqlExpression LongCount(MethodCallExpression node, params ISqlExpression[] args)
        {
            var sourceExp = confirmPredicate(concretizeGroupJoin(args[0]), args.Skip(1).Select(arg => (SqlBuilder.Expressions.BinaryExpression)arg).ToArray());
            return SqlExpression.Select(sourceExp, SqlExpression.Func(SqlOperator.Count, SqlExpression.Const(1, true)));
            //return new LazyDataAsyncProxyExpression(
            //    async (expression, accessor, cancellationToken) => await ((IAsyncEnumerable<int>)expression.SelectDataAsync(accessor, node.Method.ReturnType, cancellationToken)).FirstOrDefaultAsync(cancellationToken),
            //    (expression, accessor) => ((IEnumerable<int>)expression.SelectData(accessor, node.Method.ReturnType)).FirstOrDefault(),
            //    exp);
        }
        public virtual ISqlExpression ElementAt(MethodCallExpression node, params ISqlExpression[] args)
        {
            var exp = concretizeGroupJoin(args[0]).Skip(args[1]).Take(1m);
            return new LazyDataAsyncProxyExpression(
                (expression, accessor, cancellationToken) => ((IAsyncEnumerable<object>)expression.SelectDataAsync(accessor, node.Method.ReturnType, cancellationToken)).FirstAsync(cancellationToken),
                (expression, accessor) => ((IEnumerable<object>)expression.SelectData(accessor, node.Method.ReturnType)).First(),
                exp);
        }
        public virtual ISqlExpression ElementAtOrDefault(MethodCallExpression node, params ISqlExpression[] args)
        {
            return concretizeGroupJoin(args[0]).Skip(args[1]).Take(1m);
            //return new LazyDataAsyncProxyExpression(
            //    (expression, accessor, cancellationToken) => ((IAsyncEnumerable<object>)expression.SelectDataAsync(accessor, node.Method.ReturnType, cancellationToken)).FirstOrDefaultAsync(cancellationToken),
            //    (expression, accessor) => ((IEnumerable<object>)expression.SelectData(accessor, node.Method.ReturnType)).FirstOrDefault(),
            //    exp);
        }
        public virtual ISqlExpression FirstOrDefault(MethodCallExpression node, params ISqlExpression[] args)
        {
            return confirmPredicate(concretizeGroupJoin(args[0]), args.Skip(1).Select(arg => (SqlBuilder.Expressions.BinaryExpression)arg).ToArray()).Take(1m);
            //return new LazyDataAsyncProxyExpression(
            //    (expression, accessor, cancellationToken) => ((IAsyncEnumerable<object>)expression.SelectDataAsync(accessor, node.Method.ReturnType, cancellationToken)).FirstOrDefaultAsync(cancellationToken),
            //    (expression, accessor) => ((IEnumerable<object>)expression.SelectData(accessor, node.Method.ReturnType)).FirstOrDefault(),
            //    exp);
        }
        public virtual ISqlExpression First(MethodCallExpression node, params ISqlExpression[] args)
        {
            var exp = confirmPredicate(concretizeGroupJoin(args[0]), args.Skip(1).Select(arg => (SqlBuilder.Expressions.BinaryExpression)arg).ToArray()).Take(1m);
            return new LazyDataAsyncProxyExpression(
                (expression, accessor, cancellationToken) => ((IAsyncEnumerable<object?>)expression.SelectDataAsync(accessor, node.Method.ReturnType, cancellationToken)).FirstAsync(cancellationToken),
                (expression, accessor) => ((IEnumerable<object>)expression.SelectData(accessor, node.Method.ReturnType)).First(),
                exp);
        }
        public virtual ISqlExpression Last(MethodCallExpression node, params ISqlExpression[] args)
        {
            var exp = confirmPredicate(concretizeGroupJoin(args[0]), args.Skip(1).Select(arg => (SqlBuilder.Expressions.BinaryExpression)arg).ToArray());
            return new LazyDataAsyncProxyExpression(
                (expression, accessor, cancellationToken) => ((IAsyncEnumerable<object?>)expression.SelectDataAsync(accessor, node.Method.ReturnType, cancellationToken)).LastAsync(cancellationToken),
                (expression, accessor) => ((IEnumerable<object>)expression.SelectData(accessor, node.Method.ReturnType)).Last(),
                exp);
        }
        public virtual ISqlExpression LastOrDefault(MethodCallExpression node, params ISqlExpression[] args)
        {
            var exp = confirmPredicate(concretizeGroupJoin(args[0]), args.Skip(1).Select(arg => (SqlBuilder.Expressions.BinaryExpression)arg).ToArray());
            return new LazyDataAsyncProxyExpression(
                (expression, accessor, cancellationToken) => ((IAsyncEnumerable<object>)expression.SelectDataAsync(accessor, node.Method.ReturnType, cancellationToken)).LastOrDefaultAsync(cancellationToken),
                (expression, accessor) => ((IEnumerable<object>)expression.SelectData(accessor, node.Method.ReturnType)).LastOrDefault(),
                exp);
        }
        public virtual ISqlExpression SingleOrDefault(MethodCallExpression node, params ISqlExpression[] args)
        {
            var exp = confirmPredicate(concretizeGroupJoin(args[0]), args.Skip(1).Select(arg => (SqlBuilder.Expressions.BinaryExpression)arg).ToArray()).Take(2m);
            return new LazyDataAsyncProxyExpression(
                (expression, accessor, cancellationToken) => ((IAsyncEnumerable<object>)expression.SelectDataAsync(accessor, node.Method.ReturnType, cancellationToken)).SingleOrDefaultAsync(cancellationToken),
                (expression, accessor) => ((IEnumerable<object>)expression.SelectData(accessor, node.Method.ReturnType)).SingleOrDefault(),
                exp);
        }
        public virtual ISqlExpression Single(MethodCallExpression node, params ISqlExpression[] args)
        {
            var exp = confirmPredicate(concretizeGroupJoin(args[0]), args.Skip(1).Select(arg => (SqlBuilder.Expressions.BinaryExpression)arg).ToArray()).Take(2m);
            return new LazyDataAsyncProxyExpression(
                (expression, accessor, cancellationToken) => ((IAsyncEnumerable<object>)expression.SelectDataAsync(accessor, node.Method.ReturnType, cancellationToken)).SingleAsync(cancellationToken),
                (expression, accessor) => ((IEnumerable<object>)expression.SelectData(accessor, node.Method.ReturnType)).Single(),
                exp);
        }
        public virtual ISqlExpression Min(MethodCallExpression node, params ISqlExpression[] args)
        {
            var sourceExp = concretizeGroupJoin(args[0]);
            return buildAggregateExpression(sourceExp, SqlOperator.Min, args);
            //return new LazyDataAsyncProxyExpression(
            //    (expression, accessor, cancellationToken) => ((IAsyncEnumerable<object>)expression.SelectDataAsync(accessor, node.Method.ReturnType, cancellationToken)).SingleAsync(cancellationToken),
            //    (expression, accessor) => ((IEnumerable<object>)expression.SelectData(accessor, node.Method.ReturnType)).Single(),
            //    exp);
        }
        public virtual ISqlExpression Max(MethodCallExpression node, params ISqlExpression[] args)
        {
            var sourceExp = concretizeGroupJoin(args[0]);
            return buildAggregateExpression(sourceExp, SqlOperator.Max, args);
            //return new LazyDataAsyncProxyExpression(
            //    (expression, accessor, cancellationToken) => ((IAsyncEnumerable<object>)expression.SelectDataAsync(accessor, node.Method.ReturnType, cancellationToken)).SingleAsync(cancellationToken),
            //    (expression, accessor) => ((IEnumerable<object>)expression.SelectData(accessor, node.Method.ReturnType)).Single(),
            //    exp);
        }
        public virtual ISqlExpression Sum(MethodCallExpression node, params ISqlExpression[] args)
        {
            var sourceExp = concretizeGroupJoin(args[0]);
            return buildAggregateExpression(sourceExp, SqlOperator.Sum, args);
            //return new LazyDataAsyncProxyExpression(
            //    (expression, accessor, cancellationToken) => ((IAsyncEnumerable<object>)expression.SelectDataAsync(accessor, node.Method.ReturnType, cancellationToken)).SingleAsync(cancellationToken),
            //    (expression, accessor) => ((IEnumerable<object>)expression.SelectData(accessor, node.Method.ReturnType)).Single(),
            //    exp);
        }
        public virtual ISqlExpression Average(MethodCallExpression node, params ISqlExpression[] args)
        {
            var sourceExp = concretizeGroupJoin(args[0]);
            return buildAggregateExpression(sourceExp, SqlOperator.Avg, args);
            //return new LazyDataAsyncProxyExpression(
            //    (expression, accessor, cancellationToken) => ((IAsyncEnumerable<object>)expression.SelectDataAsync(accessor, node.Method.ReturnType, cancellationToken)).SingleAsync(cancellationToken),
            //    (expression, accessor) => ((IEnumerable<object>)expression.SelectData(accessor, node.Method.ReturnType)).Single(),
            //    exp);
        }
    }
}
