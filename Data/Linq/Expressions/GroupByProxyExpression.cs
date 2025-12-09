using EosCore.Common.Data.SqlBuilder;
using EosCore.Common.Data.SqlBuilder.Expressions;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EosCore.Common.Data.Linq.Expressions
{
    internal class GroupByProxyExpression
        : ProxyExpression<SelectExpression>
    {
        public GroupByProxyExpression(ISqlExpression? source,
            IdentifierExpression? into = null,
            params ISqlExpression[] fields) : base(SqlExpression.SelectInto(source, into, fields))
        {
        }
        public GroupByExpression? GroupBy { get => Expression.GroupBy; set => Expression.GroupBy = value; }
        public void AddField(ISqlExpression field) => Expression.AddField(field);
        public void AddFields(IEnumerable<ISqlExpression> fields) => Expression.AddFields(fields);
        public void AddCondition(BinaryExpression expression, SqlOperator sqlOperator = SqlOperator.And) => Expression.AddCondition(expression, sqlOperator);
        public void AddHaving(BinaryExpression expression, SqlOperator sqlOperator = SqlOperator.And)
        {
            if (GroupBy == null)
                GroupBy = new GroupByExpression();
            GroupBy.AddHaving(expression, sqlOperator);
        }
    }
}
