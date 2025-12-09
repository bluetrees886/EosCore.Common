using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EosCore.Common.Data.SqlBuilder.Expressions
{
    public class OffsetFilter : SqlExpression, IPartableExpression
    {
        public ISqlExpression Count
        {
            get;
            set;
        }
        public OffsetFilter(decimal count) : this(Const(count, true))
        {
        }
        public OffsetFilter(ISqlExpression count)
        {
            Count = count;
        }

        public virtual IEnumerable<ISqlExpression> ListParts()
        {
            yield return Count;
        }
    }
}
