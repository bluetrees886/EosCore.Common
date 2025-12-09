using EosCore.Common.Data.SqlBuilder.Expressions;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EosCore.Common.Data.SqlBuilder.Base
{
    internal class BlockExpressionBuilder : SqlBuilder<BlockExpression>, ISqlBuilder
    {
        public BlockExpressionBuilder(ISqlBuilderProvider provider) : base(provider) { }

        protected override void doBuildSql(BlockExpression expression, ISqlBuilderContext context)
        {
            if (expression.Items != null)
            {
                if (expression.SkipLastDelimiter)
                {
                    //donn't use ToArray, some expression is confirmed later like ConcretizeSetExpression
                    var items = expression.Items.Where(t => !t.IsNullOrEmpty());
                    using (var enumerator = items.GetEnumerator())
                    {
                        if (enumerator.MoveNext())
                        {
                            Dispatch(enumerator.Current, context);
                            while (enumerator.MoveNext())
                            {
                                context.Next(expression.Delimiter);
                                Dispatch(enumerator.Current, context);
                            }
                        }
                    }
                }
                else
                {
                    foreach (var item in expression.Items.Where(t => !t.IsNullOrEmpty()))
                    {
                        Dispatch(item, context);
                        context.Next(expression.Delimiter);
                    }
                }
            }
        }
    }
}
