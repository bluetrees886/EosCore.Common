using EosCore.Common.Data.SqlBuilder.Expressions;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EosCore.Common.Data.SqlBuilder.Base
{
    internal class UniqueFilterBuilder : SqlBuilder<UniqueFilter>, ISqlBuilder
    {
        public UniqueFilterBuilder(ISqlBuilderProvider provider) : base(provider) { }

        protected override void doBuildSql(UniqueFilter expression, ISqlBuilderContext context)
        {
            context.Append("DISTINCT");
        }
    }
}
