using EosCore.Common.Data.SqlBuilder.Expressions;
using EosCore.Common.Dynamic;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Linq.Expressions;
using System.Text;
using System.Threading.Tasks;

namespace EosCore.Common.Data.Linq.Expressions
{
    /// <summary>
    /// 用于处理join的代理类，join生成lambda表达式是严格的函数嵌套的，任何中间属性值都会逐层嵌套回上一级函数的结果
    /// GroupJoinProxyExpression，会处理Join、GroupJoin和SelectMany函数
    /// </summary>
    internal class GroupJoinProxyExpression
        : ProxyExpression<GroupJoinExpression>
    {
        private List<JoinResult> _joinResults;
        public GroupJoinProxyExpression(ISqlExpression source) 
            : base(SqlExpression.JoinGroup(source))
        {
            _joinResults = new List<JoinResult>();
        }
        public JoinExpression AddJoin(ISqlExpression expression, JoinType joinType)
        {
            return Expression.AddJoin(expression, joinType);
        }
        public JoinExpression Inner(ISqlExpression expression)
        {
            return AddJoin(expression, JoinType.Inner);
        }
        public JoinExpression Left(ISqlExpression expression)
        {
            return AddJoin(expression, JoinType.Left);
        }
        public void ChangeJoinType(int offset, JoinType type)
        {
            Expression.ChangeJoinType(offset, type);
        }
        public void AddJoinResult(JoinResult value)
        {
            _joinResults.Add(value);
        }
        public IEnumerable<JoinResult> JoinResults => _joinResults;
        public int Count => Expression.Count;
        /// <summary>
        /// 当前结果，
        /// join生成lambda表达式是严格的函数嵌套的，任何中间属性值都会逐层嵌套回上一级函数的结果
        /// </summary>
        public JoinResult? CurrentResult => _joinResults.LastOrDefault();
    }
    internal class JoinResult
    {
        private IIdentifierMap? _fieldMap;
        private IIdentifierMap _confirmFieldMap()
        {
            if (_fieldMap == null)
            {
                _fieldMap = Field.Map(Map, Offset, string.Empty);
            }
            return _fieldMap;
        }
        public JoinResultSource Source { get; private set; }
        public void ConfirmOffset()
        {
            Field?.ConfirmOffset(Map);
        }
        public IIdentifierMap FieldMap => _confirmFieldMap();
        public int Offset {  get; private set; }
        public ISqlExpression? Right { get; private set; }
        public ISqlExpression Left { get; private set; }
        public ISqlExpression Field { get; private set; }
        public IIdentifierMap Map { get; private set; }
        public JoinResult(ISqlExpression left, ISqlExpression? right, ISqlExpression field, IIdentifierMap map, int offset, JoinResultSource source)
        {
            Left = left;
            Right = right;
            Field = field;
            Map = map;
            Offset = offset;
            Source = source;
        }
    }
    internal enum JoinResultSource
    {
        Join = 1,
        GroupJoin = 2,
        SelectMany = 3,
    }
}
