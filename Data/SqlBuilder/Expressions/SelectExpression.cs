using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection.Metadata;
using System.Text;
using System.Threading.Tasks;

namespace EosCore.Common.Data.SqlBuilder.Expressions
{
    public class SelectExpression : SelectSpecification
    {
        public override IEnumerable<ISqlExpression> ListParts()
        {
            foreach (var item in base.ListParts())
                yield return item;
            if (CombineItem != null)
                yield return CombineItem;
        }
        public override bool IsEmpty => base.IsEmpty && CombineItem.IsNullOrEmpty();
        public CombineType CombineType { get; set; }
        public SelectExpression? CombineItem { get; set; }

        public SelectExpression(ISqlExpression? source, IdentifierExpression? into = default, params ISqlExpression[] fields) 
            : base(source, into, fields)
        {

        }
        public SelectExpression(SelectSpecification specification) 
            : base(specification)
        {
        }
    }
    public enum CombineType : int
    {
        Unkonwn = 0,
        Union = 1,
        UnionAll = 2,
        Except = 3,
        Intersect = 4,
    }
}
