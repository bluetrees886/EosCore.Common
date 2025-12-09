using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EosCore.Common.Data.Schema
{
    public interface IDbTable : IDbObject
    {
        DbTableType Type { get; set; }
    }
}
