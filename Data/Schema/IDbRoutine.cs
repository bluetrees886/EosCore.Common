using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EosCore.Common.Data.Schema
{
    public interface IDbRoutine : IDbObject, IDbType
    {
        string? Body { get; set; }
        string? Definition { get; set; }
        DbRoutineType Type { get; set; }
    }
}
