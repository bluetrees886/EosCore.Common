using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EosCore.Common.Data.Schema
{
    public class DbParameter : DbMember, IDbParameter
    {
        public const string InMode = "IN";
        public const string OutMode = "OUT";
        public new static string GetNameFromInformationSchema(string name)
        {
            switch (name)
            {
                case "SPECIFIC_SCHEMA":
                    return nameof(OwnerSchema);
                case "SPECIFIC_NAME":
                    return nameof(OwnerName);
                case "PARAMETER_NAME":
                    return nameof(Name);
                default:
                    return DbMember.GetNameFromInformationSchema(name);
            }
        }
        public static void SetProperties(IDataReader reader, DbParameter parameter)
        {
            switch (DbHelper.GetNetValue(reader["IS_RESULT"])?.ToString())
            {
                case DbIdentifier.Yes:
                    parameter.IsResult = true;
                    break;
                default:
                    parameter.IsResult = false;
                    break;
            }
            switch (DbHelper.GetNetValue(reader["PARAMETER_MODE"])?.ToString())
            {
                case InMode:
                    parameter.Mode = DbParameterMode.In;
                    break;
                case OutMode:
                    parameter.Mode = DbParameterMode.Out;
                    break;
                default:
                    parameter.Mode = DbParameterMode.Unkonwn;
                    break;
            }
        }
        public DbParameterMode Mode { get; set; }
        public bool IsResult { get; set; }

    }
}
