using EosCore.Common.Data.SqlBuilder.Expressions;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Linq.Expressions;
using System.Text;
using System.Threading.Tasks;

namespace EosCore.Common.Data.SqlBuilder.Base
{
    internal class JoinExpressionBuilder : SqlBuilder<JoinExpression>, ISqlBuilder
    {
        public JoinExpressionBuilder(ISqlBuilderProvider provider) : base(provider) { }

        protected override void doBuildSql(JoinExpression expression, ISqlBuilderContext context)
        {
            if (!expression.Source.IsNullOrEmpty())
            {
                var name = context.GetSourceOffsetName(expression.Offset);
                context.PushSourceName(name);
                //如Source是复杂类型则需要处理别名，如Source是简单类型则已经处理了别名不需要再次处理
                if (makeParenthesize(context, expression.Source) && !string.IsNullOrEmpty(name))
                {
                    context.Append(" AS ");
                    context.Append(brackets(name));
                }
                context.PopSourceName();
                makeFragmentsText(context, " ON ", expression.Condition);
            }
        }
    }
}
