using EosCore.Common.Data.SqlBuilder.Expressions;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Xml.Linq;

namespace EosCore.Common.Data.SqlBuilder.Base
{
    internal class FuncExpressionBuilder : SqlBuilder<FuncExpression>, ISqlBuilder
    {
        public FuncExpressionBuilder(ISqlBuilderProvider provider) : base(provider) { }

        protected override void doBuildSql(FuncExpression expression, ISqlBuilderContext context)
        {
            context.Append(expression.Name);
            context.Append("(");
            makeItemsText(context, expression.Parameters);
            context.Append(")");
        }
    }
}
