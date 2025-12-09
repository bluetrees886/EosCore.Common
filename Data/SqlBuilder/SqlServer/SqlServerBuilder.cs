using EosCore.Common.Data.SqlBuilder.Expressions;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EosCore.Common.Data.SqlBuilder.SqlServer
{
    public class SqlServerBuilder : ISqlBuilder
    {
        public void BuildSql(ISqlExpression expression, ISqlBuilderContext context)
        {
            SqlServerProvider.Instance.GetBuilder(expression).BuildSql(expression, context);
        }
        public static ISqlBuilder Instance { get; private set; } = new SqlServerBuilder();
    }
}
