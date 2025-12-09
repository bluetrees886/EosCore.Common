using EosCore.Common.Data.SqlBuilder.Expressions;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Xml.Linq;

namespace EosCore.Common.Data.SqlBuilder.Base
{
    internal class NamedExpressionBuilder : SqlBuilder<NamedExpression>, ISqlBuilder
    {
        public NamedExpressionBuilder(ISqlBuilderProvider provider) : base(provider) { }

        protected override void doBuildSql(NamedExpression expression, ISqlBuilderContext context)
        {
            var value = expression.Expression;
            if (value != null)
            {
                if (string.IsNullOrEmpty(expression.Name) ||
                    //短路名称
                    (value is ISqlNameExpression identifier &&
                    identifier.Name == expression.Name))
                {
                    Dispatch(value, context);
                }
                else
                {
                    Dispatch(value, context);
                    context.Append(" AS ");
                    context.Append(brackets(expression.Name));
                }
            }
        }
    }
}
