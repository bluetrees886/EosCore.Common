using EosCore.Common.Data.SqlBuilder.Expressions;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EosCore.Common.Data.SqlBuilder.Base
{
    public class GroupJoinExpressionBuilder : SqlBuilder<GroupJoinExpression>, ISqlBuilder
    {
        private static string[] JoinTexts = new string[] { "", " INNER", " LEFT OUTER", " RIGHT OUTER", " CROSS", " FULL" };
        public GroupJoinExpressionBuilder(ISqlBuilderProvider provider) : base(provider)
        {
        }

        protected override void doBuildSql(GroupJoinExpression expression, ISqlBuilderContext context)
        {
            var fs = expression.Where(f => !f.IsNullOrEmpty());
            JoinExpression? item;
            if ((item = fs.FirstOrDefault()) != null)
            {
                Dispatch(item, context);
                foreach (var it in fs.Skip(1))
                {
                    context.Append(JoinTexts[(int)it.Type]);
                    context.Append(" JOIN ");
                    Dispatch(it, context);
                }
            }
        }
    }
}
