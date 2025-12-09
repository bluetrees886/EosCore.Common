using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EosCore.Common.Data.SqlBuilder.Expressions
{
    public abstract class ProxyExpression : SqlExpression, ISqlExpressionProxy
    {
        public override string? ToString()
        {
            return GetInner().ToString();
        }
        public abstract ISqlExpression GetInner();

        //public virtual IEnumerable<ISqlExpression> ListParts()
        //{
        //    var inner = GetInner();
        //    if (inner is IPartableExpression)
        //        yield return inner;
        //}
    }
    public class ProxyExpression<T> : ProxyExpression, ISqlExpressionProxy, ISqlExpressionProxy<T>
        where T : ISqlExpression
    {
        public override bool IsComplex => Expression.IsComplex;
        public override bool IsEmpty => Expression.IsEmpty;
        public virtual T Expression { get; private set; }
        public ProxyExpression(T expression) : base()
        {
            Expression = expression;
        }

        public override ISqlExpression GetInner() => Expression;
    }
}
