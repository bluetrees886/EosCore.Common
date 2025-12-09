using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EosCore.Common.Data.SqlBuilder.PostgreSql
{
    public static class SqlBuilderFactoriesExtensions
    {
        public static void AddPgSql(this SqlBuilderFactories factories, string providerName = "System.Data.PgSqlClient")
        {
            factories.Add(providerName, PostgreSqlBuilder.Instance);
        }
    }
}
