using EosCore.Common.Data.SqlBuilder.Expressions;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EosCore.Common.Data.SqlBuilder.Base
{
    internal class ConditionalExpressionBuilder : SqlBuilder<ConditionalExpression>, ISqlBuilder
    {
        public ConditionalExpressionBuilder(ISqlBuilderProvider provider): base(provider) { }

        protected override void doBuildSql(ConditionalExpression expression, ISqlBuilderContext context)
        {
            makeFragmentsText(context, string.Empty, expression.Condition);
        }
    }
}
