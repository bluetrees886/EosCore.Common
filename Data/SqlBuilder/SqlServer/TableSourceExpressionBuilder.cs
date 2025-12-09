using EosCore.Common.Data.SqlBuilder.Base;
using EosCore.Common.Data.SqlBuilder.Expressions;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Xml.Linq;

namespace EosCore.Common.Data.SqlBuilder.SqlServer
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
            var pname = context.CurrentSourceName;
            if (!string.IsNullOrEmpty(pname))
            {
                context.Append(" AS ");
                context.Append(brackets(pname));
            }
            if (expression.Hints.Any())
            {
                context.Append(" WITH(");
                context.Append(string.Join(",", expression.Hints));
                context.Append(") ");
            }
        }
    }
}
