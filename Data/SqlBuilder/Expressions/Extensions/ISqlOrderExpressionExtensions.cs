using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EosCore.Common.Data.SqlBuilder.Expressions
{
    public static class ISqlOrderExpressionExtensions
    {
        public static T SortWith<T>(this T expression, params (string Field, OrderType OrderType)[] items)
            where T : ISqlOrderExpression
        {
            expression.OrderBy ??= SqlExpression.Order();
            expression.OrderBy.AddOrder(items);
            return expression;
        }
    }
}
