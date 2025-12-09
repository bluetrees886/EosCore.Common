using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EosCore.Common.Data.Schema
{
    public class DbKeyColumn : DbMember, IDbKeyColumn
    {
        public new static string GetNameFromInformationSchema(string name)
        {
            switch (name)
            {
                case "TABLE_SCHEMA":
                    return nameof(OwnerSchema);
                case "TABLE_NAME":
                    return nameof(OwnerName);
                case "COLUMN_NAME":
                    return nameof(Name);
                case "CONSTRAINT_NAME":
                    return nameof(ConstraintName);
                case "CONSTRAINT_SCHEMA":
                    return nameof(ConstraintSchema);
                case "CONSTRAINT_TYPE":
                    return nameof(ConstraintType);
                default:
                    return DbMember.GetNameFromInformationSchema(name);
            }
        }
        public static void SetProperties(IDataReader reader, DbKeyColumn column)
        {
        }
        public string? ConstraintName { get; set; }
        public string? ConstraintSchema { get; set; }
        public string? ConstraintType { get; set; }
    }
}
