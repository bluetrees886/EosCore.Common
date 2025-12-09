using System;
using System.Collections.Generic;
using System.Linq;
using System.Linq.Expressions;
using System.Text;
using System.Threading.Tasks;

namespace EosCore.Common.Data.SqlBuilder.Expressions
{
    public static class MergeExpressionExtensions
    {
        private static IdentifierExpression _makeIdentifier(string name) => SqlExpression.Identifier(name, ConstraintDirection.Target);

        public static MergeExpression OnEqual(this MergeExpression expression, string left, string right)
        {
            expression.AddCondition(SqlExpression.Operate(SqlOperator.Equal, _makeIdentifier(left), SqlExpression.Identifier(right)));
            return expression;
        }
        public static MergeExpression OnEqual(this MergeExpression expression, string left, object right)
        {
            expression.AddCondition(SqlExpression.Operate(SqlOperator.Equal, left, right));
            return expression;
        }
        public static MergeExpression On(this MergeExpression expression, SqlOperator sqlOperator, string left, object right)
        {
            expression.AddCondition(SqlExpression.Operate(sqlOperator, left, right));
            return expression;
        }
        public static MergeExpression On(this MergeExpression expression, SqlOperator sqlOperator, string left, string right)
        {
            expression.AddCondition(SqlExpression.Operate(sqlOperator, _makeIdentifier(left), SqlExpression.Identifier(right)));
            return expression;
        }
        public static MergeExpression On(this MergeExpression expression, SqlOperator sqlOperator, SqlExpression left, SqlExpression right)
        {
            expression.AddCondition(SqlExpression.Operate(sqlOperator, left, right));
            return expression;
        }
        public static MergeExpression On(this MergeExpression expression, SqlOperator sqlOperator, params (string Name, object? Value)[] items)
        {
            foreach (var op in items.Select(w => SqlExpression.Operate(sqlOperator, w.Name, w.Value)))
                expression.AddCondition(op);
            return expression;
        }
        public static MergeExpression On(this MergeExpression expression, SqlOperator sqlOperator, params KeyValuePair<string, object?>[] items)
        {
            foreach (var op in items.Select(w => SqlExpression.Operate(sqlOperator, w.Key, w.Value)))
                expression.AddCondition(op);
            return expression;
        }
        public static MergeExpression UpdateWhenMatche(this MergeExpression expression, UpdateExpression update)
        {
            expression.MatchedUpdate = ThenExpression.Then(update);
            return expression;
        }
        public static MergeExpression DeleteWhenMatche(this MergeExpression expression)
        {
            expression.MatchedDelete = ThenExpression.ThenDelete();
            return expression;
        }
        public static MergeExpression InsertWhenNotMatche(this MergeExpression expression, InsertExpression insert)
        {
            expression.NotMatched = insert;
            return expression;
        }
        public static MergeExpression UpdateWhenNotMatcheBySource(this MergeExpression expression, UpdateExpression update)
        {
            expression.NotMatchedBySourceUpdate = ThenExpression.Then(update);
            return expression;
        }
        public static MergeExpression DeleteWhenNotMatcheBySource(this MergeExpression expression)
        {
            expression.NotMatchedBySourceDelete = ThenExpression.ThenDelete();
            return expression;
        }
    }
}
