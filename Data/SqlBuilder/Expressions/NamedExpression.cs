using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EosCore.Common.Data.SqlBuilder.Expressions
{
    public abstract class NamedExpression : SqlExpression, ISqlNamedExpression, IPartableExpression
    {
        public override bool IsEmpty => string.IsNullOrEmpty(Name);
        public virtual IEnumerable<ISqlExpression> ListParts()
        {
            if (Expression != null)
                yield return Expression;
        }
        public string? Name
        {
            get;
            set;
        }
        public abstract ISqlExpression? Expression { get; }
        public NamedExpression(string? name)
        {
            Name = name;
        }

    }
    public class NamedExpression<T> : NamedExpression
        where T : ISqlExpression
    {
        public override bool IsEmpty => Value.IsNullOrEmpty() && string.IsNullOrEmpty(Name);
        public T? Value
        {
            get;
            set;
        }

        public override ISqlExpression? Expression { get => Value; }
        public NamedExpression(string? name, T? value) : base(name)
        {
            Value = value;
        }
    }
}
