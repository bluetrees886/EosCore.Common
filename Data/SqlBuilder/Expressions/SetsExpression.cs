using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EosCore.Common.Data.SqlBuilder.Expressions
{
    public class SetsExpression : ListExpression<ISqlExpression>
    {
        public override bool IsComplex => true;
        public SetsExpression(params ISqlExpression[] items) : base(items)
        {
        }
    }
}
