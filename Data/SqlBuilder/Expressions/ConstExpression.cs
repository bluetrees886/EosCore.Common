using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EosCore.Common.Data.SqlBuilder.Expressions
{
    public class ConstExpression : SqlExpression, IPartableExpression
    {
        public virtual IEnumerable<ISqlExpression> ListParts()
        {
            if (Value is ISqlExpression expression)
                yield return expression;
        }
        public bool IsDirect {  get; set; }
        public bool IsNullable() => Value == null && !IsDirect;
        public object? Value
        {
            get;
            private set;
        }
        public ConstExpression(object? value, bool isDirect = false)
        {
            Value = value;
            IsDirect = isDirect;
        }
    }
}
