using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EosCore.Common.Data.Schema
{
    public class DbMember : DbTypeIdentifier, IDbTypeMember
    {
        public new static string GetNameFromInformationSchema(string name)
        {
            switch (name)
            {
                case "ORDINAL_POSITION":
                    return nameof(OrdinalPosition);
                default:
                    return DbType.GetNameFromInformationSchema(name);
            }
        }
        public string? OwnerSchema { get; set; }
        public string? OwnerName { get; set; }
        public int OrdinalPosition { get; set; }
        public override string ToString()
        {
            if (!string.IsNullOrEmpty(OwnerSchema))
                return $"{OwnerSchema}.{OwnerName}.{Name}";
            return $"{OwnerName}.{Name}";
        }
    }
}
