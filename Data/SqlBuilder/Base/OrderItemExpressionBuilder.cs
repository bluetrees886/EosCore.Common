using EosCore.Common.Data.SqlBuilder.Expressions;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Linq.Expressions;
using System.Text;
using System.Threading.Tasks;

namespace EosCore.Common.Data.SqlBuilder.Base
{
    internal class OrderItemExpressionBuilder
        : SqlBuilder<OrderItemExpression>, ISqlBuilder
    {
        protected override void doBuildSql(OrderItemExpression expression, ISqlBuilderContext context)
        {
            if (!expression.Item.IsNullOrEmpty())
            {
                makeFragmentsText(context, string.Empty, expression.Item.Parenthesize());
                if (!string.IsNullOrEmpty(expression.Collate))
                {
                    context.Append(" COLLATE ");
                    context.Append(expression.Collate);
                }
                if (expression.Type == OrderType.Desc)
                    context.Append(" DESC");
            }
        }
        public OrderItemExpressionBuilder(ISqlBuilderProvider provider) : base(provider)
        {

        }
    }
}
