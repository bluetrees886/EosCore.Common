using EosCore.Common.Data.SqlBuilder.Expressions;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EosCore.Common.Data.SqlBuilder.Base
{
    internal class SelectStatementBuilder : SqlBuilder<SelectStatement>, ISqlBuilder
    {
        public SelectStatementBuilder(ISqlBuilderProvider provider) : base(provider) { }

        protected override void doBuildSql(SelectStatement expression, ISqlBuilderContext context)
        {
            if (!expression.QueryItem.IsNullOrEmpty())
            {
                Dispatch(expression.QueryItem, context);
                makeFragmentsText(context, " ", expression.OrderBy);
            }
        }
    }
}
