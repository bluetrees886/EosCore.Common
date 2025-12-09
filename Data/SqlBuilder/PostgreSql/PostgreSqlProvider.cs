using EosCore.Common.Data.SqlBuilder.Base;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using System.Text;
using System.Threading.Tasks;

namespace EosCore.Common.Data.SqlBuilder.PostgreSql
{
    internal class PostgreSqlProvider : SqlBuildeProvider, ISqlBuilderProvider
    {
        public static new ISqlBuilderProvider Instance { get; private set; } = new PostgreSqlProvider();
        protected override void initialize()
        {
            base.initialize();
            registeAssemblyBuilders(Assembly.GetExecutingAssembly(), typeof(PostgreSqlProvider).Namespace);
        }
        protected PostgreSqlProvider() : base()
        {

        }
    }
}
