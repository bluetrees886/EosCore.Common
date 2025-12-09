using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EosCore.Common.Data.SqlBuilder.Expressions
{
    public static class ThenExpressionExtensions
    {
        private static IdentifierExpression _makeIdentifier(string name) => SqlExpression.Identifier(name, ConstraintDirection.Target);
        public static ThenExpression Where(this ThenExpression expression, SqlOperator sqlOperator, SelectStatement left, SelectStatement right)
        {
            expression.AddCondition(SqlExpression.Operate(sqlOperator, left, right));
            return expression;
        }
        public static ThenExpression Where(this ThenExpression expression, SqlOperator sqlOperator, string left, object right)
        {
            expression.AddCondition(SqlExpression.Operate(sqlOperator, _makeIdentifier(left), SqlExpression.Const(right)));
            return expression;
        }
        public static ThenExpression Where(this ThenExpression expression, SqlOperator sqlOperator, params KeyValuePair<string, object?>[] items)
        {
            foreach (var op in items.Select(w => SqlExpression.Operate(sqlOperator, _makeIdentifier(w.Key), SqlExpression.Const(w.Value))))
                expression.AddCondition(op);
            return expression;
        }
    }
}
