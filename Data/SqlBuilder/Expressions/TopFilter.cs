using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EosCore.Common.Data.SqlBuilder.Expressions
{
    public class TopFilter : SqlExpression, IPartableExpression
    {
        public TopFilterType Type
        {
            get;
            set;
        }
        public ISqlExpression Count
        {
            get;
            set;
        }
        public TopFilter(decimal count, TopFilterType type = TopFilterType.Count) : this(Const(count, true), type)
        {
        }
        public TopFilter(ISqlExpression count, TopFilterType type = TopFilterType.Count)
        {
            Count = count;
            Type = type;
        }

        public virtual IEnumerable<ISqlExpression> ListParts()
        {
            yield return Count;
        }
    }
    public enum TopFilterType
    {
        Count = 1,
        Percentage = 2,
        WithTies = 3,
    }
}
