using EosCore.Common.Data.SqlBuilder.Expressions;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EosCore.Common.Data.SqlBuilder.Base
{
    public static class OutputsExpressionBuilderExtensions
    {
        public static void Build<K, T>(this K builder, T expression, ISqlBuilderContext context)
            where T : SqlExpression, IOutputsExpression
            where K : SqlBuilder<T>
        {
            builder.makeItemsText(context, expression.Outputs);
        }
    }
}
