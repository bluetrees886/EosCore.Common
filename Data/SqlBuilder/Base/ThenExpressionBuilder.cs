using EosCore.Common.Data.SqlBuilder.Expressions;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Linq.Expressions;
using System.Text;
using System.Threading.Tasks;

namespace EosCore.Common.Data.SqlBuilder.Base
{
    internal class ThenExpressionBuilder : SqlBuilder<ThenExpression>, ISqlBuilder
    {
        public ThenExpressionBuilder(ISqlBuilderProvider provider) : base(provider) { }

        protected override void doBuildSql(ThenExpression expression, ISqlBuilderContext context)
        {
            var pre = makeFragmentsText(context, "AND ", expression.Condition);
            makeFragmentsText(context, pre ? " THEN " : "THEN ", expression.GetInner());
        }
    }
}
