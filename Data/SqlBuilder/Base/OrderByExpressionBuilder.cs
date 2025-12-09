using EosCore.Common.Data.SqlBuilder.Expressions;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EosCore.Common.Data.SqlBuilder.Base
{
    internal class OrderByExpressionBuilder : SqlBuilder<OrderByExpression>, ISqlBuilder
    {
        public OrderByExpressionBuilder(ISqlBuilderProvider provider) : base(provider) { }

        protected override void doBuildSql(OrderByExpression expression, ISqlBuilderContext context)
        {
            var pre = makeItemsText(context, "ORDER BY ", expression.Where(it => !it.IsEmpty).Select(it => it));
            makeFragmentsText(context, pre ? " " : string.Empty, expression.OffsetFetch);
        }
    }
}
