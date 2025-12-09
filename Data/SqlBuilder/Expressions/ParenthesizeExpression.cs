using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EosCore.Common.Data.SqlBuilder.Expressions
{
    public abstract class ParenthesizeExpression : SqlExpression, ISqlInnerExpression, IPartableExpression
    {
        public abstract ISqlExpression? GetInner();

        public virtual IEnumerable<ISqlExpression> ListParts()
        {
            var inner = GetInner();
            if (inner != null)
                yield return inner;
        }
    }
    public class ParenthesizeExpression<T> : ParenthesizeExpression
        where T : ISqlExpression
    {
        public override bool IsEmpty => Expression.IsNullOrEmpty();
        public T? Expression
        {
            get;
            set;
        }
        public override ISqlExpression? GetInner() => Expression;
    }
}
