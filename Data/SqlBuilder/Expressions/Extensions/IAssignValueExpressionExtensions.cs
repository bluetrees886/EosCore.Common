using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EosCore.Common.Data.SqlBuilder.Expressions
{
    public static class IAssignValueExpressionExtensions
    {
        private static IdentifierExpression _makeIdentifier(string name) => SqlExpression.Identifier(name, ConstraintDirection.Target);

        public static T Set<T>(this T expression, string left, string right)
            where T : IAssignValueExpression
        {
            expression.SetValue(SqlExpression.Operate(SqlOperator.Assign, _makeIdentifier(left), SqlExpression.Identifier(right)));
            return expression;
        }
        public static T Set<T>(this T expression, string left, SqlExpression right)
            where T : IAssignValueExpression
        {
            expression.SetValue(SqlExpression.Operate(SqlOperator.Assign, _makeIdentifier(left), right));
            return expression;
        }
        public static T SetValue<T>(this T expression, string left, object? right)
            where T : IAssignValueExpression
        {
            expression.SetValue(SqlExpression.Operate(SqlOperator.Assign, _makeIdentifier(left), SqlExpression.Const(right)));
            return expression;
        }
        public static T SetValue<T>(this T expression, params KeyValuePair<string, object?>[] items)
            where T : IAssignValueExpression
        {
            foreach (var op in items.Select(w => SqlExpression.Operate(SqlOperator.Assign, w.Key, w.Value)))
                expression.SetValue(op);
            return expression;
        }
        public static T SetValue<T>(this T expression, params (string left, object? right)[] items)
            where T : IAssignValueExpression
        {
            foreach (var op in items.Select(w => SqlExpression.Operate(SqlOperator.Assign, w.left, w.right)))
                expression.SetValue(op);
            return expression;
        }
        public static T SetValue<T>(this T expression, IDictionary<string, object?> items)
            where T : IAssignValueExpression
        {
            foreach (var op in items.Select(w => SqlExpression.Operate(SqlOperator.Assign, w.Key, w.Value)))
                expression.SetValue(op);
            return expression;
        }
    }
}
