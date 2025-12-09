using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EosCore.Common.Data.Schema
{
    public interface IDbKeyColumn : IDbMember
    {
        string? ConstraintName { get; set; }
        string? ConstraintSchema { get; set; }
        string? ConstraintType { get; set; }
    }
}
