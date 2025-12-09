using EosCore.Common.Data.SqlBuilder.Expressions;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EosCore.Common.Data.SqlBuilder.Base
{
    internal class IgnoreSqlBuilder : ISqlBuilder
    {
        public static ISqlBuilder Instance { get; } = new IgnoreSqlBuilder();
        public void BuildSql(ISqlExpression expression, ISqlBuilderContext context)
        {
        }

        public void OffsetBuildSql(ISqlExpression expression, ISqlBuilderContext context, int offset)
        {
        }

        private IgnoreSqlBuilder()
        {

        }
    }
}
