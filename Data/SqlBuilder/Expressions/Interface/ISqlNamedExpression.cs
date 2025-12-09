using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EosCore.Common.Data.SqlBuilder.Expressions
{
    public interface ISqlNamedExpression : ISqlNameExpression
    {
        ISqlExpression? Expression { get; }
    }
}
