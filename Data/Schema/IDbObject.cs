using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EosCore.Common.Data.Schema
{
    public interface IDbObject
    {
        string? Name { get; set; }
        string? Schema { get; set; }
    }
}
