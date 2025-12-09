using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EosCore.Common.Data.SqlBuilder.Expressions
{
    public class ComplexExpression : SqlExpression
    {
        public override bool IsComplex => true;
    }
}
