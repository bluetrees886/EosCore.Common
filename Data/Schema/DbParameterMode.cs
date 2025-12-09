using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EosCore.Common.Data.Schema
{
    public enum DbParameterMode : byte
    {
        Unkonwn = 0,
        In = 1,
        Out = 2
    }
}
