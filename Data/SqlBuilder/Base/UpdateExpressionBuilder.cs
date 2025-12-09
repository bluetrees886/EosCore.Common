using EosCore.Common.Data.SqlBuilder.Expressions;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EosCore.Common.Data.SqlBuilder.Base
{
    internal class UpdateExpressionBuilder : SqlBuilder<UpdateExpression>, ISqlBuilder
    {
        public UpdateExpressionBuilder(ISqlBuilderProvider provider) : base(provider) { }

        protected override void doBuildSql(UpdateExpression expression, ISqlBuilderContext context)
        {
            context.Append("UPDATE");
            makeFragmentsText(context, " ", expression.Target);
            makeFragmentsText(context, " TOP ", expression.Top);
            context.Append(" SET ");
            makeItemsText(context, expression.Assigns);
            this.Build(expression, context);
            makeFragmentsText(context, " FROM ", expression.Source.Parenthesize());
            makeFragmentsText(context, " WHERE ", expression.Condition);
        }
    }
}
