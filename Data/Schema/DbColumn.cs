using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EosCore.Common.Data.Schema
{
    public class DbColumn : DbMember, IDbColumn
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
                default:
                    return DbMember.GetNameFromInformationSchema(name);
            }
        }
        public static void SetProperties(IDataReader reader, DbColumn column)
        {
            switch (DbHelper.GetNetValue(reader["IS_NULLABLE"])?.ToString())
            {
                case DbIdentifier.Yes:
                    column.Nullable = true;
                    break;
                default:
                    column.Nullable = false;
                    break;
            }
        }
        public bool Nullable { get; set; }
    }
}
