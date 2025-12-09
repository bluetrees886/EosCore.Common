using EosCore.Common.Data.SqlBuilder.Expressions;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Xml.Linq;

namespace EosCore.Common.Data.SqlBuilder.Base
{
    internal class IdentifierExpressionBuilder : BaseIdentifierExpressionBuilder<IdentifierExpression>, ISqlBuilder
    {
        public IdentifierExpressionBuilder(ISqlBuilderProvider provider) : base(provider) { }

        protected override void doBuildSql(IdentifierExpression expression, ISqlBuilderContext context)
        {
            if (!string.IsNullOrEmpty(expression.Name))
            {
                string? name = getConstraintName(expression, context);
                if (string.IsNullOrEmpty(name))
                    context.Append(expression.IsDirect ? expression.Name : brackets(expression.Name));
                else
                    context.Append($"{brackets(name)}.{brackets(expression.Name)}");
            }
        }
    }
}
