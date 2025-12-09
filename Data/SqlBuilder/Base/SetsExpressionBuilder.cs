using EosCore.Common.Data.SqlBuilder.Expressions;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EosCore.Common.Data.SqlBuilder.Base
{
    internal class SetsExpressionBuilder : SqlBuilder<SetsExpression>, ISqlBuilder
    {
        public SetsExpressionBuilder(ISqlBuilderProvider provider) : base(provider) { }

        protected override void doBuildSql(SetsExpression expression, ISqlBuilderContext context)
        {
            makeItemsText(context, expression);
        }
    }
}
