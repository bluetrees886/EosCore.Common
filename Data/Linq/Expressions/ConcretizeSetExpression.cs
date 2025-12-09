using EosCore.Common.Data.SqlBuilder.Expressions;
using System;
using System.Collections;
using System.Collections.Generic;
using System.Text;

namespace EosCore.Common.Data.Linq.Expressions
{
    internal class ConcretizeSetExpression : ProxyExpression<BlockExpression>
    {
        internal class ConcretizeSetExpressionEnumerable : IEnumerable<ISqlExpression>
        {
            private IEnumerable<ISqlExpression> _setExpression;
            private Func<ISqlExpression, ISqlExpression> _selector;
            public IEnumerable<ISqlExpression> Select()
            {
                foreach (var expression in _setExpression)
                {
                    yield return _selector(expression);
                }
            }

            public IEnumerator<ISqlExpression> GetEnumerator()
            {
                return Select().GetEnumerator();
            }

            IEnumerator IEnumerable.GetEnumerator()
            {
                return ((IEnumerable)Select()).GetEnumerator();
            }

            public ConcretizeSetExpressionEnumerable(IEnumerable<ISqlExpression> setExpression, Func<ISqlExpression, ISqlExpression> selector)
            {
                _setExpression = setExpression;
                _selector = selector;
            }
        }
        public ConcretizeSetExpression(IEnumerable<ISqlExpression> setExpression, string delimiter, Func<ISqlExpression, ISqlExpression> selector)
            : base(new BlockExpression(new ConcretizeSetExpressionEnumerable(setExpression, selector), delimiter, true))
        {
        }
    }
}
