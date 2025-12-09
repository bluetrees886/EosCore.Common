using EosCore.Common.Data.SqlBuilder.Expressions;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EosCore.Common.Data.SqlBuilder.Base
{
    internal class OffsetFilterBuilder : SqlBuilder<OffsetFilter>, ISqlBuilder
    {
        protected override void doBuildSql(OffsetFilter expression, ISqlBuilderContext context)
        {
            makeFragmentsText(context, "OFFSET ", expression.Count);
        }
        public OffsetFilterBuilder(ISqlBuilderProvider provider) : base(provider) { }
    }
}
