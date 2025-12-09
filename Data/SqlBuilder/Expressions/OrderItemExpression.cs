using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EosCore.Common.Data.SqlBuilder.Expressions
{
    public class OrderItemExpression : SqlExpression, IPartableExpression
    {
        public override bool IsEmpty => Item.IsNullOrEmpty();
        public OrderType Type { get; set; } 
        public ISqlExpression? Item { get; set; }
        public string? Collate { get; set; }

        public virtual IEnumerable<ISqlExpression> ListParts()
        {
            if (Item != null)
                yield return Item;
        }
    }
    public enum OrderType
    {
        Asc = 1,
        Desc = 2,
    }
}
