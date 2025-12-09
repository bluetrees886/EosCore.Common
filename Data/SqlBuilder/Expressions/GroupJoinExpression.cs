using System;
using System.Collections.Generic;
using System.Linq;
using System.Linq.Expressions;
using System.Text;
using System.Threading.Tasks;

namespace EosCore.Common.Data.SqlBuilder.Expressions
{
    public class GroupJoinExpression : EnumerableExpression<JoinExpression>, IPartableExpression
    {
        private List<JoinExpression> _joins;
        public override IEnumerable<ISqlExpression> ListParts()
        {
            foreach(var item in base.ListParts())
                yield return item;
            foreach(var item in _joins)
                yield return item;
        }
        public override IEnumerable<JoinExpression> Expressions => _joins;
        public void ChangeJoinType(int offset, JoinType type)
        {
            if (offset < _joins.Count)
                _joins[offset].Type = type;
        }
        public void AddJoin(JoinExpression expression)
        {
            _joins.Add(expression);
        }
        public int Count => _joins.Count;
        public GroupJoinExpression(ISqlExpression expression)
        {
            _joins = new List<JoinExpression>
            {
                new JoinExpression(expression, 0)
            };
        }
    }
}
