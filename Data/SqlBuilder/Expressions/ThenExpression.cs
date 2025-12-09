using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EosCore.Common.Data.SqlBuilder.Expressions
{
    public abstract class ThenExpression : ConditionalExpression, ISqlInnerExpression, IPartableExpression
    {
        private static SqlExpression _delete = Query("DELETE");
        private static ThenExpression _thenDelete = Then(_delete);
        public override IEnumerable<ISqlExpression> ListParts()
        {
            foreach (var item in base.ListParts())
                yield return item;
            var inner = GetInner();
            if (inner != null)
                yield return inner;
        }
        public override bool IsEmpty => base.IsEmpty;
        public static ThenExpression<T> Then<T>(T expression)
            where T : SqlExpression
        {
            return new ThenExpression<T>() { Expression = expression };
        }
        public static ThenExpression ThenDelete() => _thenDelete;
        public bool HasCondition => !base.IsEmpty;
        public abstract ISqlExpression? GetInner();
    }
    public class ThenExpression<T> : ThenExpression
        where T : ISqlExpression
    {
        public override bool IsEmpty => (Expression.IsNullOrEmpty()) && base.IsEmpty;
        public T? Expression
        {
            get;
            set;
        }
        public override ISqlExpression? GetInner() => Expression;
    }
}
