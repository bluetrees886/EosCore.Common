using EosCore.Common.Data.SqlBuilder.Expressions;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EosCore.Common.Data.SqlBuilder.Base
{
    internal class ConstExpressionBuilder
        : SqlBuilder<ConstExpression>, ISqlBuilder
    {
        protected override void doBuildSql(ConstExpression expression, ISqlBuilderContext context)
        {
            if (expression.Value == null)
            {
                if (expression.IsDirect)
                {
                    context.Append("(");
                    context.Append(NullText);
                    context.Append(")");
                }
                else
                {
                    var para = context.CreateParameter();
                    context.Append(para.ParameterName);
                }
            }
            else if (expression.Value is ISqlExpression exp)
            {
                Dispatch(exp, context);
            }
            else
            {
                if (expression.IsDirect)
                {
                    context.Append(expression.Value.ToString());
                }
                else
                {
                    foreach (var para in context.CreateParameter(expression.Value))
                        context.Append(para.ParameterName);
                }
            }
        }

        public ConstExpressionBuilder(ISqlBuilderProvider provider) : base(provider)
        {
        }
    }
}
