using EosCore.Common.Data.SqlBuilder.Base;
using EosCore.Common.Data.SqlBuilder.Expressions;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EosCore.Common.Data.SqlBuilder.SqlServer
{
    internal class SelectSpecificationBuilder<T> : SqlBuilder<T>, ISqlBuilder
        where T : SelectSpecification
    {
        public SelectSpecificationBuilder(ISqlBuilderProvider provider) : base(provider) { }

        protected virtual ISqlExpression? getOrderBy(T expression, ISqlBuilderContext context)
        {
            var orderBy = expression.OrderBy;
            OrderByExpression? newOrderBy;
            if (!expression.Offset.IsNullOrEmpty())
            {
                newOrderBy = SqlExpression.Order();
                if (orderBy.IsNullOrEmpty())
                {
                    newOrderBy.AddOrder(new OrderItemExpression()
                    {
                        Item = SqlExpression.Query("(SELECT 1)"),
                        Type = OrderType.Asc
                    });
                }
                else
                {
                    newOrderBy.AddOrder(orderBy.ToArray());
                }
                newOrderBy.OffsetFetch = new OffsetFetch()
                {
                    Count = expression.Offset.Count,
                    FetchCount = expression.Top?.Count,
                    Fetch = FetchType.Next,
                    FetchRow = OffsetFetchRowType.Rows,
                    OffsetRow = OffsetFetchRowType.Rows,
                };
            }
            else
            {
                newOrderBy = orderBy;
            }
            return newOrderBy;
        }
        protected override void doBuildSql(T expression, ISqlBuilderContext context)
        {
            var name = context.CurrentSourceName;
            context.Append("SELECT");

            if (expression.Offset.IsNullOrEmpty())
                makeFragmentsText(context, " ", expression.Unique, expression.Top);
            else
                makeFragmentsText(context, " ", expression.Unique);

            context.Append(" ");
            makeItemsText(context, expression.Fields, SysIdentifierExpression.Any());
            makeFragmentsText(context, " INTO ", expression.Into);
            if (!expression.Source.IsNullOrEmpty())
            {
                context.Append(" FROM ");
                //如Target是复杂类型则需要自己处理别名
                if (makeParenthesize(context, expression.Source) && !string.IsNullOrEmpty(name))
                {
                    context.Append(" AS ");
                    context.Append(brackets(name));
                }
            }
            makeFragmentsText(context, " WHERE ", expression.Condition);

            makeFragmentsText(context, " ", expression.GroupBy, getOrderBy(expression, context));
        }
    }
    internal class SelectSpecificationBuilder : SelectSpecificationBuilder<SelectSpecification>, ISqlBuilder
    {
        public SelectSpecificationBuilder(ISqlBuilderProvider provider) : base(provider) { }
    }
}
