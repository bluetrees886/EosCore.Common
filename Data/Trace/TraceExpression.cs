using EosCore.Common.Data.SqlBuilder.Expressions;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EosCore.Common.Data.Trace
{
    public class TraceExpression
    {
        public TraceContext Context { get; private set; }
        public SqlExpression Expression { get; private set; }
        public TraceExpression(TraceContext context, SqlExpression expression)
        {
            Context = context;
            Expression = expression;
        }
    }
}
