using EosCore.Common.Data.SqlBuilder.Expressions;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EosCore.Common.Data.SqlBuilder.Base
{
    internal class SysIdentifierExpressionBuilder: BaseIdentifierExpressionBuilder<SysIdentifierExpression>, ISqlBuilder
    {
        public SysIdentifierExpressionBuilder(ISqlBuilderProvider provider) : base(provider) { }

        protected override void doBuildSql(SysIdentifierExpression expression, ISqlBuilderContext context)
        {
            if (SysIdentifierExpression.IsAny(expression))
            {
                string? name = getConstraintName(expression, context);
                if (string.IsNullOrEmpty(name))
                    context.Append(AnyText);
                else
                    context.Append($"{brackets(name)}.{AnyText}");
            }
            else if (expression == SysIdentifierExpression.Null)
            {
                context.Append(NullText);
            }
            else if (expression == SysIdentifierExpression.Identity)
            {
                context.Append("@@IDENTITY");
            }
            else if (expression == SysIdentifierExpression.None)
            {

            }
        }
    }
}
