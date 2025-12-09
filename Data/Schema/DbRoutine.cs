using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EosCore.Common.Data.Schema
{
    public class DbRoutine : DbTypeObject, IDbRoutine
    {
        public const string ProcedureType = "PROCEDURE";
        public const string FunctionType = "FUNCTION";
        public new static string GetNameFromInformationSchema(string name)
        {
            switch (name)
            {
                case "ROUTINE_SCHEMA":
                    return nameof(Schema);
                case "ROUTINE_NAME":
                    return nameof(Name);
                case "ROUTINE_DEFINITION":
                    return nameof(Definition);
                case "ROUTINE_BODY":
                    return nameof(Body);
                default:
                    return DbType.GetNameFromInformationSchema(name);
            }
        }
        public static void SetProperties(IDataReader reader, DbRoutine routine)
        {
            switch (DbHelper.GetNetValue(reader["ROUTINE_TYPE"])?.ToString())
            {
                case ProcedureType:
                    routine.Type = DbRoutineType.Procudure;
                    break;
                case FunctionType:
                    routine.Type = DbRoutineType.Function;
                    break;
                default:
                    routine.Type = DbRoutineType.Unkonwn;
                    break;
            }
        }
        public string? Definition { get; set; }
        public string? Body { get; set; }
        public DbRoutineType Type { get; set; }
        public override string ToString()
        {
            return $"{base.ToString()}[{Type}]";
        }
    }
}
