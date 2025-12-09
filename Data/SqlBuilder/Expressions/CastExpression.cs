using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EosCore.Common.Data.SqlBuilder.Expressions
{
    public class CastExpression : SqlExpression, IPartableExpression
    {
        public override bool IsEmpty => Expression == null || Expression.IsEmpty;
        public ISqlExpression? Expression { get; set; }

        public string? Type { get; set; }

        public IEnumerable<ISqlExpression> ListParts()
        {
            if (Expression != null)
                yield return Expression;
        }
    }
}
