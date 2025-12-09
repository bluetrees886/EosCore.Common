using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EosCore.Common.Data.SqlBuilder
{
    public struct DbName
    {
        public string Schema;
        public string Name;
        public DbName(string? schema, string name)
        {
            Schema = schema ?? string.Empty;
            Name = name;
        }
    }
}
