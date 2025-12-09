using EosCore.Common.Data.SqlBuilder.Base;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using System.Text;
using System.Threading.Tasks;

namespace EosCore.Common.Data.SqlBuilder.SqlServer
{
    internal class SqlServerProvider : SqlBuildeProvider, ISqlBuilderProvider
    {
        public static new ISqlBuilderProvider Instance { get; private set; } = new SqlServerProvider();
        protected override void initialize()
        {
            base.initialize();
            registeAssemblyBuilders(Assembly.GetExecutingAssembly(), typeof(SqlServerProvider).Namespace);
        }

        public override string InitialBracket => "[";
        public override string ClosingBracket => "]";
        protected SqlServerProvider() : base()
        {

        }
    }
}
