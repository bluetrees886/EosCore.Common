using EosCore.Common.Data.SqlBuilder.Expressions;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Text;
using System.Threading.Tasks;

namespace EosCore.Common.Data.SqlBuilder.Base
{
    internal class GroupByExpressionBuilder : SqlBuilder<GroupByExpression>, ISqlBuilder
    {
        public GroupByExpressionBuilder(ISqlBuilderProvider provider) : base(provider) { }
        protected bool isConst(ISqlExpression expr)
        {
            return expr.Unproxy() is ConstExpression;
        }

        protected override void doBuildSql(GroupByExpression expression, ISqlBuilderContext context)
        {
            //去掉空表达式和常量表达式
            var exps = expression.Where(it => !it.IsEmpty && !isConst(it)).Select(it => it).ToArray();
            //不为空则生成
            if (exps.Length > 0)
            {
                var pre = makeItemsText(context, "GROUP BY ", exps);
                makeFragmentsText(context, pre ? " " : string.Empty, expression.Having);
            }
        }
    }
}
