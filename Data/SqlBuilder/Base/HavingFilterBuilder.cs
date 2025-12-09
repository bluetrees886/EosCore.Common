using EosCore.Common.Data.SqlBuilder.Expressions;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EosCore.Common.Data.SqlBuilder.Base
{
    internal class HavingFilterBuilder : SqlBuilder<HavingFilter>, ISqlBuilder
    {
        public HavingFilterBuilder(ISqlBuilderProvider provider) : base(provider) { }

        protected override void doBuildSql(HavingFilter expression, ISqlBuilderContext context)
        {
            makeFullFragmentsText(context, "HAVING(", ")", string.Empty, expression.Condition);
        }
    }
}
