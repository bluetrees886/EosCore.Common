using EosCore.Common.Data.SqlBuilder.Expressions;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Linq.Expressions;
using System.Text;
using System.Threading.Tasks;

namespace EosCore.Common.Data.SqlBuilder.Base
{
    internal class InsertExpressionBuilder : SqlBuilder<InsertExpression>, ISqlBuilder
    {
        public InsertExpressionBuilder(ISqlBuilderProvider provider):base(provider) { }

        protected override void doBuildSql(InsertExpression expression, ISqlBuilderContext context)
        {
            context.Append("INSERT");
            makeFragmentsText(context, " TOP ", expression.Top);
            makeFragmentsText(context, " INTO ", expression.Target);
            context.Append("(");
            makeItemsText(context, expression.Assigns.Select(s => s.Left));
            context.Append(")");
            this.Build(expression, context);
            if (expression.Source == null)
            {
                context.Append(" VALUES(");
                makeItemsText(context, expression.Assigns.Select(s => s.Right));
                context.Append(")");
            }
            else
            {
                makeFragmentsText(context, string.Empty, expression.Source);
            }
        }
    }
}
