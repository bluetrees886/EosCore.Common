using EosCore.Common.Data.SqlBuilder.Expressions;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EosCore.Common.Data.SqlBuilder.SqlServer
{
    internal class SelectExpressionBuilder : SelectSpecificationBuilder<SelectExpression>, ISqlBuilder
    {
        private static string[] CombineText = new[] { " UNION ", " UNION ", " UNION ALL ", " EXCEPT ", " INTERSECT " };
        public SelectExpressionBuilder(ISqlBuilderProvider provider) : base(provider) { }

        protected override void doBuildSql(SelectExpression expression, ISqlBuilderContext context)
        {
            context.PushSourceName();
            base.doBuildSql(expression, context);
            context.PopSourceName();
            if (!expression.CombineItem.IsNullOrEmpty())
            {
                if (!expression.IsEmpty)
                {
                    context.Append(CombineText[(int)expression.CombineType]);
                }
                Dispatch(expression.CombineItem, context);
            }
        }
    }
}
