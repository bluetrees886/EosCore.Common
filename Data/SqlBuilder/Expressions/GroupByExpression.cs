using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EosCore.Common.Data.SqlBuilder.Expressions
{
    public class GroupByExpression : ListExpression<ISqlExpression>, IPartableExpression
    {
        public override IEnumerable<ISqlExpression> ListParts()
        {
            foreach (var item in base.ListParts())
                yield return item;
            if (Having != null)
                yield return Having;
        }
        public override bool IsEmpty => base.IsEmpty && Having.IsNullOrEmpty();
        public HavingFilter? Having;
    }
}
