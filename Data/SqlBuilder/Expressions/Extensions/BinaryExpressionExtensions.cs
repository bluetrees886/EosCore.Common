using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EosCore.Common.Data.SqlBuilder.Expressions
{
    public static class BinaryExpressionExtensions
    {
        public static BinaryExpression After(this BinaryExpression expression, SqlOperator sqlOperator, SqlExpression right)
        {
            if (expression.Right == null)
            {
                expression.SqlOperator = sqlOperator;
                expression.Right = right;
            }
            if (expression.Left == null)
            {
                expression.SqlOperator = sqlOperator;
                expression.Left = right;
            }
            else
            {
                return new BinaryExpression(expression, right, sqlOperator);
            }
            return expression;
        }
        public static BinaryExpression Before(this BinaryExpression expression, SqlOperator sqlOperator, ISqlExpression left)
        {
            if (expression.Left == null)
            {
                expression.SqlOperator = sqlOperator;
                expression.Left = left;
            }
            if (expression.Right == null)
            {
                expression.SqlOperator = sqlOperator;
                expression.Right = left;
            }
            else
            {
                return new BinaryExpression(left, expression, sqlOperator);
            }
            return expression;
        }
    }
}
