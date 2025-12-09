using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EosCore.Common.Data.SqlBuilder.Expressions
{
    public class OrderByExpression : ListExpression<OrderItemExpression>, IPartableExpression
    {
        public override IEnumerable<ISqlExpression> ListParts()
        {
            foreach (var item in base.ListParts())
                yield return item;
            if (OffsetFetch != null)
                yield return OffsetFetch;
        }
        public OffsetFetch? OffsetFetch { get; set; }
    }
}
