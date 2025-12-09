using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EosCore.Common.Data.Schema
{
    public interface IDbType
    {
        string? Default { get; set; }
        string? DataType { get; set; }
        string? CharSetName { get; set; }
        string? CharMaxLength { get; set; }
        string? CharOctetLength { get; set; }
        string? NumberPrecision { get; set; }
        string? NumberPrecisionRadix { get; set; }
        string? NumberScale { get; set; }
        string? DateTimePrecision { get; set; }
    }
}
