using EosCore.Common.Data.SqlBuilder.Expressions;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EosCore.Common.Data.SqlBuilder.Base
{
    internal class ProxyExpressionBuilder : SqlBuilder<ISqlExpressionProxy>, ISqlBuilder
    {
        protected override void doBuildSql(ISqlExpressionProxy expression, ISqlBuilderContext context)
        {
            //ISqlExpression exp;
            //if ((exp = expression.GetInner()) != null)
            //    Dispatch(exp, context);
            Dispatch(expression.GetInner(), context);
        }
        public ProxyExpressionBuilder(ISqlBuilderProvider provider) : base(provider)
        {
        }
    }
}
