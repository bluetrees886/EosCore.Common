using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EosCore.Common.Data.SqlBuilder.Expressions
{
    public class TableSourceExpression : SqlExpression, IPartableExpression
    {
        public override bool IsEmpty => Name.IsNullOrEmpty();
        public override bool IsComplex => false;

        private List<string> _hints = new List<string>();
        public TableSourceExpression Hint(params string[] hints)
        {
            _hints.AddRange(hints);
            return this;
        }

        public virtual IEnumerable<ISqlExpression> ListParts()
        {
            yield return Name;
        }

        public IdentifierExpression Name
        {
            get;
            set;
        }
        public IEnumerable<string> Hints
        {
            get
            {
                return _hints;
            }
        }
        public TableSourceExpression(string name, bool isDirect = false)
            : this(Identifier(name, isDirect: isDirect))
        {
        }
        public TableSourceExpression(IdentifierExpression source)
        {
            Name = source;
        }
    }
}
