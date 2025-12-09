using EosCore.Common.Data.SqlBuilder.Expressions;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Linq.Expressions;
using System.Text;
using System.Threading.Tasks;

namespace EosCore.Common.Data.SqlBuilder.Base
{
    internal class DeleteExpressionBuilder : SqlBuilder<DeleteExpression>, ISqlBuilder
    {
        public DeleteExpressionBuilder(ISqlBuilderProvider provider) : base(provider) { }

        protected override void doBuildSql(DeleteExpression expression, ISqlBuilderContext context)
        {
            context.Append("DELETE");
            makeFragmentsText(context, " TOP ", expression.Top);
            this.Build(expression, context);
            makeFragmentsText(context, " FROM ", expression.Target);
            makeFragmentsText(context, " WHERE ", expression.Condition);
        }
    }
}
