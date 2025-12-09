using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EosCore.Common.Data.Schema
{
    public enum DbTableType : byte
    {
        Unkonwn = 0,
        Table = 1,
        View = 2
    }
}
