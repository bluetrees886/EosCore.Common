using EosCore.Common.Data.SqlBuilder.Expressions;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EosCore.Common.Data.SqlBuilder.Base
{
    internal class CastExpressionBuilder : SqlBuilder<CastExpression>, ISqlBuilder
    {
        public CastExpressionBuilder(ISqlBuilderProvider provider) : base(provider)
        {
        }

        protected override void doBuildSql(CastExpression expression, ISqlBuilderContext context)
        {
            if (!expression.Expression.IsNullOrEmpty())
            {
                if (!string.IsNullOrWhiteSpace(expression.Type))
                    makeFullFragmentsText(context, "CAST(", $" AS {expression.Type})", "", expression.Expression);
                else
                    Dispatch(expression.Expression, context);
            }
        }
    }
}
