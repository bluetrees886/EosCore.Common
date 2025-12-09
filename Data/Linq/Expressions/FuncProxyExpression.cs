using EosCore.Common.Data.SqlBuilder.Expressions;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EosCore.Common.Data.Linq.Expressions
{
    internal class FuncProxyExpression
        : ProxyExpression<ISqlExpression>
    {
        public string Name { get; set; }
        public IEnumerable<ISqlExpression> Arguments {  get; set; }
        public FuncProxyExpression(string name, ISqlExpression expression, params ISqlExpression[] args)
            : base(expression)
        {
            Name = name;
            Arguments = args;
        }
    }
}
