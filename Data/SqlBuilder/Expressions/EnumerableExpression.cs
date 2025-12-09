using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using System.Linq.Expressions;
using System.Text;
using System.Threading.Tasks;

namespace EosCore.Common.Data.SqlBuilder.Expressions
{
    public class EnumerableExpression<T> : SqlExpression, IEnumerable<T>, IEnumerable, IPartableExpression
        where T : ISqlExpression
    {
        private IEnumerable<T> _expressions;
        public virtual IEnumerable<ISqlExpression> ListParts()
        {
            foreach (var part in Expressions)
            {
                yield return part;
            }
        }

        public virtual IEnumerable<T> Expressions { get => _expressions; }

        public IEnumerator<T> GetEnumerator()
        {
            return Expressions.GetEnumerator();
        }

        IEnumerator IEnumerable.GetEnumerator()
        {
            return ((IEnumerable)Expressions).GetEnumerator();
        }

        public EnumerableExpression() : this(Enumerable.Empty<T>())
        {

        }
        public EnumerableExpression(IEnumerable<T> expressions)
        {
            _expressions = expressions;
        }
    }
    public class EnumerableExpression : EnumerableExpression<ISqlExpression>
    {
        public EnumerableExpression() : base()
        {

        }
        public EnumerableExpression(IEnumerable<ISqlExpression> expressions) : base(expressions)
        {
        }
        public override string ToString()
        {
            return string.Join(",", this.Select(item => item.ToString()));
        }
    }
}
