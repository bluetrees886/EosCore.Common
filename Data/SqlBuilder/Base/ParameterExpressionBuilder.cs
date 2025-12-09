using EosCore.Common.Data.SqlBuilder.Expressions;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Xml.Linq;

namespace EosCore.Common.Data.SqlBuilder.Base
{
    internal class ParameterExpressionBuilder : SqlBuilder<ParameterExpression>, ISqlBuilder
    {
        public ParameterExpressionBuilder(ISqlBuilderProvider provider) : base(provider) { }

        protected override void doBuildSql(ParameterExpression expression, ISqlBuilderContext context)
        {
            if (expression.Value != null)
            {
                Dispatch(expression.Value, context);
            }
            else if (!string.IsNullOrEmpty(expression.Name))
            {
                context.Append("@");
                context.Append(expression.Name);
            }
        }
    }
}
