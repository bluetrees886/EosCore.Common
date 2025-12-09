using EosCore.Common.Data.SqlBuilder.Expressions;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EosCore.Common.Data.SqlBuilder.SqlServer
{
    internal class SysIdentifierExpressionBuilder : Base.SysIdentifierExpressionBuilder, ISqlBuilder
    {
        public SysIdentifierExpressionBuilder(ISqlBuilderProvider provider) : base(provider) { }

        protected override void doBuildSql(SysIdentifierExpression expression, ISqlBuilderContext context)
        {
            if (expression == SysIdentifierExpression.Identity)
            {
                context.Append("SCOPE_IDENTITY()");
            }
            else
            {
                base.doBuildSql(expression, context);
            }
        }
    }
}
