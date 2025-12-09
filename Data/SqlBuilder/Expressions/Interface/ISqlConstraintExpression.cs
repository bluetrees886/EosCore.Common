using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EosCore.Common.Data.SqlBuilder.Expressions
{
    public interface ISqlConstraintExpression : ISqlExpression
    {
        int? Offset { get; set; }
        ConstraintDirection Direction { get; set; }
    }
}
