using EosCore.Common.Data.SqlBuilder.Expressions;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EosCore.Common.Data.SqlBuilder.Base
{
    internal class TableSourceExpressionBuilder : SqlBuilder<TableSourceExpression>, ISqlBuilder
    {
        public TableSourceExpressionBuilder(ISqlBuilderProvider provider) : base(provider) { }

        protected override void doBuildSql(TableSourceExpression expression, ISqlBuilderContext context)
        {
            //处理表名不需要当前名称，置空
            context.PushSourceName(string.Empty);
            Dispatch(expression.Name, context);
            context.PopSourceName();
            var sourceName = context.CurrentSourceName;
            if (!string.IsNullOrEmpty(sourceName))
            {
                context.Append(" AS ");
                context.Append(brackets(sourceName));
            }
            if (expression.Hints.Any())
            {
                context.NotSupported($"Not supported {expression.GetType()}.{nameof(expression.Hints)}");
            }
        }
    }
}
