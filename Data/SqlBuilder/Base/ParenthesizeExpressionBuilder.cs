using EosCore.Common.Data.SqlBuilder.Expressions;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Linq.Expressions;
using System.Text;
using System.Threading.Tasks;

namespace EosCore.Common.Data.SqlBuilder.Base
{
    internal class ParenthesizeExpressionBuilder : SqlBuilder<ParenthesizeExpression>, ISqlBuilder
    {
        public ParenthesizeExpressionBuilder(ISqlBuilderProvider provider) : base(provider) { }

        protected override void doBuildSql(ParenthesizeExpression expression, ISqlBuilderContext context)
        {
            makeParenthesize(context, expression.GetInner());
        }
    }
}
