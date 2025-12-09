using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EosCore.Common.Data.SqlBuilder.SqlServer
{
    public static class SqlBuilderFactoriesExtensions
    {
        public static void AddSqlServer(this SqlBuilderFactories factories, string providerName = "System.Data.SqlClient")
        {
            factories.Add(providerName, SqlServerBuilder.Instance);
        }
    }
}
