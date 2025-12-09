using EosCore.Common.Data.SqlBuilder.Expressions;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EosCore.Common.Data.SqlBuilder.Base
{
    internal class NotSupportedSqlBuilder : ISqlBuilder
    {
        public static ISqlBuilder Instance { get; } = new NotSupportedSqlBuilder();
        public void BuildSql(ISqlExpression expression, ISqlBuilderContext context)
        {
            context.NotSupported($"Not supported {expression.GetType()}");
        }

        public void OffsetBuildSql(ISqlExpression expression, ISqlBuilderContext context, int offset)
        {
            context.NotSupported($"Not supported {expression.GetType()}");
        }

        private NotSupportedSqlBuilder() { }
    }
}
