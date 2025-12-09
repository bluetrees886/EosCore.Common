using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EosCore.Common.Data.Schema
{
    public interface IDbParameter : IDbTypeMember
    {
        DbParameterMode Mode { get; set; }
        bool IsResult { get; set; }
    }
}
