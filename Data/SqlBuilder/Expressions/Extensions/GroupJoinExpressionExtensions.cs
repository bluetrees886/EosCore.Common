using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EosCore.Common.Data.SqlBuilder.Expressions
{
    public static class GroupJoinExpressionExtensions
    {
        public static JoinExpression AddJoin(this GroupJoinExpression expressions, ISqlExpression source, JoinType type)
        {
            var exp = SqlExpression.Join(source, expressions.Count, type);
            expressions.AddJoin(exp);
            return exp;
        }
        public static JoinExpression Left(this GroupJoinExpression expressions, ISqlExpression source)
        {
            return expressions.AddJoin(source, JoinType.Left);
        }
        public static JoinExpression Right(this GroupJoinExpression expressions, ISqlExpression source)
        {
            return expressions.AddJoin(source, JoinType.Right);
        }
        public static JoinExpression Inner(this GroupJoinExpression expressions, ISqlExpression source)
        {
            return expressions.AddJoin(source, JoinType.Inner);
        }
        public static JoinExpression Full(this GroupJoinExpression expressions, ISqlExpression source)
        {
            return expressions.AddJoin(source, JoinType.Full);
        }
        public static JoinExpression Cross(this GroupJoinExpression expressions, ISqlExpression source)
        {
            return expressions.AddJoin(source, JoinType.Cross);
        }
    }
}
