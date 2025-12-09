using EosCore.Common.Data.SqlBuilder.Base;
using EosCore.Common.Data.SqlBuilder.Expressions;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Linq.Expressions;
using System.Text;
using System.Threading.Tasks;

namespace EosCore.Common.Data.SqlBuilder.SqlServer
{
    internal class TopFilterBuilder : SqlBuilder<TopFilter>, ISqlBuilder
    {
        protected override void doBuildSql(TopFilter expression, ISqlBuilderContext context)
        {
            context.Append("TOP(");
            Dispatch(expression.Count, context);
            context.Append(")");
            if (expression.Type == TopFilterType.Percentage)
                context.Append(" PERCENT");
            else if (expression.Type == TopFilterType.WithTies)
                context.Append(" WITH TIES");
        }
        public TopFilterBuilder(ISqlBuilderProvider provider) : base(provider) { }
    }
}
