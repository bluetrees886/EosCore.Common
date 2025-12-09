using EosCore.Common.Data.SqlBuilder.Expressions;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Linq.Expressions;
using System.Text;
using System.Threading.Tasks;

namespace EosCore.Common.Data.Linq.Visitors
{
    internal class ExpressionTypeVisitor : IExpressionTypeVisitor
    {
        protected ISqlExpression[] _take2(ISqlExpression[] args)
        {
            if (args.Length > 1)
                return new[] { args[0], args[1] };
            else if (args.Length > 0)
                return new[] { args[0], SqlExpression.Empty };
            else
                return new[] { SqlExpression.Empty, SqlExpression.Empty };
        }
        protected virtual string getSqlType(Type type)
        {
            if (type == typeof(long) || type == typeof(ulong))
                return "BIGINT";
            if (type == typeof(int) || type == typeof(uint))
                return "INTEGER";
            if (type == typeof(short) || type == typeof(ushort))
                return "SMALLINT";
            //if (type == typeof(byte) || type == typeof(sbyte))
            //    return "TINYINT";
            if (type == typeof(float))
                return "FLOAT";
            if (type == typeof(double))
                return "DOUBLE PRECISION";
            if (type == typeof(decimal))
                return "DECIMAL";
            if (type == typeof(DateTime))
                return "DATETIME";
            if (type == typeof(DateTimeOffset))
                return "TIMESTAMP";
            if (type == typeof(bool))
                return "BIT";
            if (type == typeof(string))
                return "CHARACTER VARYING";
            return "";
        }
        protected virtual SqlOperator getSqlOperator(ExpressionType expressionType)
        {
            switch (expressionType)
            {
                case ExpressionType.GreaterThan:
                    return SqlOperator.Greater;
                case ExpressionType.LessThan:
                    return SqlOperator.Less;
                case ExpressionType.GreaterThanOrEqual:
                    return SqlOperator.GreaterEqual;
                case ExpressionType.LessThanOrEqual:
                    return SqlOperator.LessEqual;
                case ExpressionType.NotEqual:
                    return SqlOperator.NotEqual;
                case ExpressionType.Equal:
                    return SqlOperator.Equal;
                case ExpressionType.And:
                case ExpressionType.AndAlso:
                    return SqlOperator.And;
                case ExpressionType.Or:
                case ExpressionType.OrElse:
                    return SqlOperator.Or;
                case ExpressionType.Assign:
                    return SqlOperator.Assign;
                case ExpressionType.Add:
                    return SqlOperator.Add;
                case ExpressionType.Subtract:
                    return SqlOperator.Subtract;
                case ExpressionType.Multiply:
                    return SqlOperator.Multiply;
                case ExpressionType.Divide:
                    return SqlOperator.Divide;
                case ExpressionType.Modulo:
                    return SqlOperator.Modulo;
                case ExpressionType.ExclusiveOr:
                    return SqlOperator.ExclusiveOr;
                case ExpressionType.Negate:
                    return SqlOperator.Negate;
            }
            return SqlOperator.None;
        }
        public virtual ISqlExpression Visit(Expression node, ExpressionType expressionType, params ISqlExpression[] args)
        {
            switch (expressionType)
            {
                case ExpressionType.Convert:
                    return Convert(node, args);
                case ExpressionType.Quote:
                    return Quote(node, args);
                case ExpressionType.Not:
                    return Not(node, args);
                default:
                    var args2 = _take2(args);
                    return SqlExpression.Operate(getSqlOperator(expressionType), args2[0], args2[1]);
            }
        }
        public virtual ISqlExpression Convert(Expression node, params ISqlExpression[] args)
        {
            return SqlExpression.Cast(args[0], getSqlType(node.Type));
        }
        public virtual ISqlExpression Not(Expression node, params ISqlExpression[] args)
        {
            return SqlExpression.Operate(SqlOperator.Not, SqlExpression.Empty, args[0]);
        }
        public virtual ISqlExpression Quote(Expression node, params ISqlExpression[] args)
        {
            return args[0];
        }
    }
}
