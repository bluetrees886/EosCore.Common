using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EosCore.Common.Data.SqlBuilder.Expressions
{
    public class SelectStatement : SqlExpression, ISqlOrderExpression, IPartableExpression
    {
        public override bool IsEmpty => QueryItem.IsNullOrEmpty();
        public override bool IsComplex => QueryItem.IsNotNullAndComplex();
        public SelectExpression QueryItem { get; set; }
        public OrderByExpression? OrderBy { get; set; }
        public SelectStatement(SelectExpression source) : base()
        {
            QueryItem = source;
        }

        public virtual IEnumerable<ISqlExpression> ListParts()
        {
            yield return QueryItem;
            if (OrderBy != null)
                yield return OrderBy;
        }
    }
}
