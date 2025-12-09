using EosCore.Common.Data.Linq.Expressions;
using EosCore.Common.Data.SqlBuilder.Expressions;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Linq.Expressions;
using System.Text;
using System.Threading.Tasks;

namespace EosCore.Common.Data.Linq.Visitors
{
    internal class EnumerableMethodVisitor : ObjectMethodVisitor
    {
        private static ISqlExpression _concretizeParameter(ISqlExpression expression, ISqlExpression value)
        {
            if (expression is ParameterIdentifierExpression parameterIdentifier)
            {
                parameterIdentifier.Value = value;
            }
            else if (expression is ISqlExpressionProxy proxy)
            {
                _concretizeParameter(proxy.GetInner(), value);
            }
            else if (expression is IPartableExpression partable)
            {
                foreach (var item in partable.ListParts())
                {
                    _concretizeParameter(item, value);
                }
            }
            else if (expression is SqlBuilder.Expressions.ParameterExpression parameterExp)
            {
                parameterExp.Value = value;
            }
            return expression;
        }
        public virtual ISqlExpression Any(MethodCallExpression node, params ISqlExpression[] args)
        {
            if (args[0] is SetsExpression setExp)
            {
                return new ConcretizeSetExpression(setExp.Expressions, $" {SqlExpression.GetOperatorName(SqlOperator.Or)} ", exp => _concretizeParameter(args[1], exp));
            }
            return args[0];
        }
        public virtual ISqlExpression All(MethodCallExpression node, params ISqlExpression[] args)
        {
            if (args[0] is SetsExpression setExp)
            {
                return new ConcretizeSetExpression(setExp.Expressions, $" {SqlExpression.GetOperatorName(SqlOperator.And)} ", exp => _concretizeParameter(args[1], exp));
            }
            return args[0];
        }
        public virtual ISqlExpression Contains(MethodCallExpression node, params ISqlExpression[] args)
        {
            return SqlExpression.In(args[1], args[0]);
        }
        public virtual ISqlExpression Count(MethodCallExpression node, params ISqlExpression[] args)
        {
            var sourceExp = confirmPredicate(concretizeGroupJoin(args[0]), args.Skip(1).Select(arg => (SqlBuilder.Expressions.BinaryExpression)arg).ToArray());
            return SqlExpression.Func(SqlOperator.Count, SqlExpression.Const(1, true));
            
            //return SelectExpression.Select(sourceExp, SqlExpression.Func(SqlOperator.Count, SqlExpression.Const(1, true)));

            //return new LazyDataAsyncProxyExpression(
            //    async (expression, accessor, cancellationToken) => await ((IAsyncEnumerable<int>)expression.SelectDataAsync(accessor, node.Method.ReturnType, cancellationToken)).FirstOrDefaultAsync(cancellationToken),
            //    (expression, accessor) => ((IEnumerable<int>)expression.SelectData(accessor, node.Method.ReturnType)).FirstOrDefault(),
            //    exp);
        }
        public virtual ISqlExpression LongCount(MethodCallExpression node, params ISqlExpression[] args)
        {
            var sourceExp = confirmPredicate(concretizeGroupJoin(args[0]), args.Skip(1).Select(arg => (SqlBuilder.Expressions.BinaryExpression)arg).ToArray());
            return SqlExpression.Func(SqlOperator.Count, SqlExpression.Const(1, true));
            //return SelectExpression.Select(sourceExp, SqlExpression.Func(SqlOperator.Count, SqlExpression.Const(1, true)));

            //return new LazyDataAsyncProxyExpression(
            //    async (expression, accessor, cancellationToken) => await ((IAsyncEnumerable<int>)expression.SelectDataAsync(accessor, node.Method.ReturnType, cancellationToken)).FirstOrDefaultAsync(cancellationToken),
            //    (expression, accessor) => ((IEnumerable<int>)expression.SelectData(accessor, node.Method.ReturnType)).FirstOrDefault(),
            //    exp);
        }
        public virtual ISqlExpression DefaultIfEmpty(MethodCallExpression node, params ISqlExpression[] args)
        {
            return new FuncProxyExpression(node.Method.Name, args[0], args.Skip(1).ToArray());
            //var exp = args[0];
            //return exp;
        }
        public EnumerableMethodVisitor() : base() { }
    }
}
