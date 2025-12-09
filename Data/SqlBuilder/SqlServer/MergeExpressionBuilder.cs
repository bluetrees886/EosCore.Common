using EosCore.Common.Data.SqlBuilder.Base;
using EosCore.Common.Data.SqlBuilder.Expressions;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Linq.Expressions;
using System.Text;
using System.Threading.Tasks;

namespace EosCore.Common.Data.SqlBuilder.SqlServer
{
    internal class MergeExpressionBuilder : SqlBuilder<MergeExpression>, ISqlBuilder
    {
        private IEnumerable<ThenExpression?> _conditionalSort(params ThenExpression?[] items)
        {
            return items.OrderByDescending(it => it == null ? -1 : (it.HasCondition ? 1 : 0));
        }
        public MergeExpressionBuilder(ISqlBuilderProvider provider) : base(provider) { }

        protected override void doBuildSql(MergeExpression expression, ISqlBuilderContext context)
        {
            context.Append("MERGE");
            makeFragmentsText(context, " ", expression.Top);
            makeFragmentsText(context, " INTO ", expression.Target.Parenthesize());
            context.Append(" AS ");
            var targetName = context.PushTargetName();
            context.Append(brackets(targetName));
            makeFragmentsText(context, " USING ", expression.Source.Parenthesize());
            var sourceName = context.PushSourceName();
            context.Append(" AS ");
            context.Append(brackets(sourceName));

            makeFragmentsText(context, " ON ", expression.Condition);

            foreach (var item in _conditionalSort(expression.MatchedUpdate, expression.MatchedDelete))
                makeFragmentsText(context, " WHEN MATCHED ", item);

            makeFragmentsText(context, " WHEN NOT MATCHED THEN ", expression.NotMatched);

            foreach (var item in _conditionalSort(expression.NotMatchedBySourceUpdate, expression.NotMatchedBySourceDelete))
                makeFragmentsText(context, " WHEN NOT MATCHED BY SOURCE ", item);

            this.Build(expression, context);
            context.PopSourceName();
            context.PopTargetName();
            //MERGE必须分号结尾
            context.Append(";");
        }
    }
}
