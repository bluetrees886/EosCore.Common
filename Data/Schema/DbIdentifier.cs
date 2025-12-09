using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EosCore.Common.Data.Schema
{
    public class DbIdentifier
    {
        public string? Name { get; set; }
        public const string Yes = "YES";
        public const string No = "NO";
        public const string In = "IN";
        public const string Out = "OUT";
        public const string InOut = "INOUT";
        public const string Unicode = "UNICODE";
        public override string ToString()
        {
            return Name ?? string.Empty;
        }
    }
}
