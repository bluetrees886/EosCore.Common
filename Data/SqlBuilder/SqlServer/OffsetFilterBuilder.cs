using EosCore.Common.Data.SqlBuilder.Base;
using EosCore.Common.Data.SqlBuilder.Expressions;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EosCore.Common.Data.SqlBuilder.SqlServer
{
    internal class OffsetFilterBuilder : SqlBuilder<OffsetFilter>, ISqlBuilder
    {
        protected override void doBuildSql(OffsetFilter expression, ISqlBuilderContext context)
        {
            var count = expression.Count;
            if (count.IsNullOrEmpty())
                count = SqlExpression.Const(0);
            makeFullFragmentsText(context, "OFFSET", " ROWS", " ", count);
        }
        public OffsetFilterBuilder(ISqlBuilderProvider provider) : base(provider) { }
    }
}
