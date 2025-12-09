using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EosCore.Common.Data.Schema
{
    public class DbTypeIdentifier : DbType, IDbType, IDbIdentifier
    {
        public string? Name { get; set; }
        public override string ToString()
        {
            return Name ?? string.Empty;
        }
    }
}
