using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EosCore.Common.Data.Schema
{
    class DbTable : DbObject, IDbTable
    {
        
        public static string GetNameFromInformationSchema(string name)
        {
            switch (name)
            {
                case "TABLE_SCHEMA":
                    return nameof(Schema);
                case "TABLE_NAME":
                    return nameof(Name);
                default:
                    return name;
            }
        }
        public static void SetProperties(IDataReader reader, DbTable table)
        {
            switch (DbHelper.GetNetValue(reader["TABLE_TYPE"])?.ToString())
            {
                case "BASE TABLE":
                    table.Type = DbTableType.Table;
                    break;
                case "VIEW":
                    table.Type = DbTableType.View;
                    break;
                default:
                    table.Type = DbTableType.Unkonwn;
                    break;
            }
        }
        public DbTableType Type { get; set; }
    }
}
