using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EosCore.Common.Data.Schema
{
    public class DbType : IDbType
    {
        public static string GetNameFromInformationSchema(string name)
        {
            switch (name)
            {
                case "DATA_TYPE":
                    return nameof(DataType);
                case "COLUMN_DEFAULT":
                    return nameof(Default);
                case "CHARACTER_MAXIMUM_LENGTH":
                    return nameof(CharMaxLength);
                case "CHARACTER_OCTET_LENGTH":
                    return nameof(CharOctetLength);
                case "NUMERIC_PRECISION":
                    return nameof(NumberPrecision);
                case "NUMERIC_PRECISION_RADIX":
                    return nameof(NumberPrecisionRadix);
                case "NUMERIC_SCALE":
                    return nameof(NumberScale);
                case "DATETIME_PRECISION":
                    return nameof(DateTimePrecision);
                case "CHARACTER_SET_NAME":
                    return nameof(CharSetName);
                default:
                    return name;
            }
        }
        public string? Default { get; set; }
        public string? DataType { get; set; }
        public string? CharSetName { get; set; }
        public string? CharMaxLength { get; set; }
        public string? CharOctetLength { get; set; }
        public string? NumberPrecision { get; set; }
        public string? NumberPrecisionRadix { get; set; }
        public string? NumberScale { get; set; }
        public string? DateTimePrecision { get; set; }
    }
}
