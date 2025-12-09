using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EosCore.Common.Data.SqlBuilder.Expressions
{
    public static class ISqlGroupExpressionExtensions
    {
        public static T Having<T>(this T expression, params BinaryExpression[] conditions)
            where T : ISqlGroupExpression
        {
            expression.GroupBy = SqlExpression.Group(conditions);
            return expression;
        }
    }
}
