using EosCore.Common.Data.SqlBuilder.Base;
using EosCore.Common.Data.SqlBuilder.Expressions;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Linq.Expressions;
using System.Text;
using System.Threading.Tasks;

namespace EosCore.Common.Data.SqlBuilder.Base
{
    internal class TopFilterBuilder : SqlBuilder<TopFilter>, ISqlBuilder
    {
        protected override void doBuildSql(TopFilter expression, ISqlBuilderContext context)
        {
            makeFragmentsText(context, "LIMIT ", expression.Count);
        }
        public TopFilterBuilder(ISqlBuilderProvider provider) : base(provider) { }
    }
}
