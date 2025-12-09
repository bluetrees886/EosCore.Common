using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EosCore.Common.Data.Schema
{
    public interface IDbMember : IDbIdentifier
    {
        string? OwnerName { get; set; }
        string? OwnerSchema { get; set; }
        int OrdinalPosition { get; set; }
    }
}
