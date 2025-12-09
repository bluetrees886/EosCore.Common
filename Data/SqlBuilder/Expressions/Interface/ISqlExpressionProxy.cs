using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EosCore.Common.Data.SqlBuilder.Expressions
{
    public interface ISqlExpressionProxy : ISqlExpression
    {
        ISqlExpression GetInner();
    }
    public interface ISqlExpressionProxy<T> : ISqlExpressionProxy
        where T : ISqlExpression
    {
        T Expression { get; }
    }
}
