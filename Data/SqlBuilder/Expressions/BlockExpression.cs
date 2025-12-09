using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EosCore.Common.Data.SqlBuilder.Expressions
{
    public class BlockExpression : ComplexExpression, IEnumerable<ISqlExpression>, IPartableExpression
    {
        public string Delimiter {  get; set; }
        public bool SkipLastDelimiter { get; set; }
        public virtual IEnumerable<ISqlExpression> ListParts() => _items;
        public override bool IsEmpty => !_items.Where(t => !t.IsNullOrEmpty()).Any();
        private IEnumerable<ISqlExpression> _items;
        public IEnumerable<ISqlExpression> Items
        {
            get
            {
                return _items;
            }
        }
        public BlockExpression() : this(new EnumerableExpression<ISqlExpression>())
        {
        }
        public BlockExpression(IEnumerable<ISqlExpression> expressions, string delimiter = ";", bool skipLastDelimiter = false) : base()
        {
            _items = expressions;
            Delimiter = delimiter;
            SkipLastDelimiter = skipLastDelimiter;
        }

        public IEnumerator<ISqlExpression> GetEnumerator()
        {
            return _items.GetEnumerator();
        }

        IEnumerator IEnumerable.GetEnumerator()
        {
            return ((IEnumerable)_items).GetEnumerator();
        }
    }
}
