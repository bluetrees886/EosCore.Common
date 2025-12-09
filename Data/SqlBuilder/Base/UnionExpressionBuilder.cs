using EosCore.Common.Data.SqlBuilder.Expressions;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace EosCore.Common.Data.SqlBuilder.Base
{
    internal class UnionExpressionBuilder : SqlBuilder<UnionExpression>, ISqlBuilder
    {
        private static string[] UnionNames = new string[] { " UNION ", " UNION ALL " };
        protected override void doBuildSql(UnionExpression expression, ISqlBuilderContext context)
        {
            var parts = expression.ListParts().ToArray();
            if (parts.Length > 0)
            {
                var unionName = UnionNames[(int)expression.Type];
                context.PushSourceName(string.Empty);
                makeParenthesize(context, parts[0]);
                if (parts.Length > 1)
                {
                    for (var i = 1; i < parts.Length; i++)
                    {
                        context.Append(unionName);
                        makeParenthesize(context, parts[i]);
                    }
                }
                context.PopSourceName();
            }
        }
        public UnionExpressionBuilder(ISqlBuilderProvider provider) : base(provider)
        {
        }
    }
}
