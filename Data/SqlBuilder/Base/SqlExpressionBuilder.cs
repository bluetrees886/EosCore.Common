using EosCore.Common.Data.SqlBuilder.Expressions;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EosCore.Common.Data.SqlBuilder.Base
{
    internal class SqlExpressionBuilder : SqlBuilder<SqlExpression>, ISqlBuilder
    {
        public SqlExpressionBuilder(ISqlBuilderProvider provider) : base(provider)
        {
        }

        protected override void doBuildSql(SqlExpression expression, ISqlBuilderContext context)
        {
            
        }
    }
}
