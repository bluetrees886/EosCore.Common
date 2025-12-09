using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EosCore.Common.Data.Schema
{
    public class DbTypeObject : DbTypeIdentifier, IDbType, IDbIdentifier, IDbObject
    {
        public string? Schema { get; set; }
        public override string ToString()
        {
            return !string.IsNullOrEmpty(Schema) ? $"{Schema}.{base.ToString()}" : base.ToString();
        }
    }
}
