using EosCore.Common.Data.SqlBuilder.Base;
using EosCore.Common.Data.SqlBuilder.Expressions;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EosCore.Common.Data.SqlBuilder.SqlServer
{
    internal class OutputExpressionBuilder : SqlBuilder<OutputExpression>, ISqlBuilder
    {
        public OutputExpressionBuilder(ISqlBuilderProvider provider) : base(provider) { }

        protected override void doBuildSql(OutputExpression expression, ISqlBuilderContext context)
        {
            if (expression.InsertedFields.Any() || expression.DeletedFields.Any())
            {
                context.Append(" OUTPUT ");
                context.PushSourceName("INSERTED");
                try
                {
                    makeItemsText(context, expression.InsertedFields);
                }
                finally
                {
                    context.PopSourceName();
                }
                context.PushSourceName("DELETED");
                try
                {
                    makeItemsText(context, expression.DeletedFields);
                }
                finally
                {
                    context.PopSourceName();
                }
                makeFragmentsText(context, " INTO ", expression.IntoTarget);
            }
        }
    }
}
