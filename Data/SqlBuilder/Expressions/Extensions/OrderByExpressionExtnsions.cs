using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EosCore.Common.Data.SqlBuilder.Expressions
{
    public static class OrderByExpressionExtnsions
    {
        public static OrderByExpression AddOrder(this OrderByExpression expression, params (string Field, OrderType OrderType)[] items)
        {
            expression.AddRange(items.Select(it => SqlExpression.OrderItem(it.Field, it.OrderType)));
            return expression;
        }
        public static OrderByExpression AddOrder(this OrderByExpression expression, params OrderItemExpression[] items)
        {
            expression.AddRange(items);
            return expression;
        }
    }
}
