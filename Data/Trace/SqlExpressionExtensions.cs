using EosCore.Common.Data.SqlBuilder.Expressions;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EosCore.Common.Data.Trace
{
    public static class SqlExpressionExtensions
    {
        public static ISqlExpressionResult Result(this ISqlExpression expression, params string[] keys)
        {
            return new SqlExpressionResult(expression, keys);
        }
    }
}
