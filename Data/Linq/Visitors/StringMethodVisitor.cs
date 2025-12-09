using EosCore.Common.Data.SqlBuilder.Expressions;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Linq.Expressions;
using System.Text;
using System.Threading.Tasks;

namespace EosCore.Common.Data.Linq.Visitors
{
    internal class StringMethodVisitor : ObjectMethodVisitor
    {
        protected virtual ISqlExpression propareLike(ISqlExpression expression)
        {
            if (expression is ConstExpression constExp)
            {
                if (constExp.Value != null && constExp.Value is string)
                {
                    return SqlExpression.Const($"%{constExp.Value}%");
                }
            }
            else if (expression is SqlBuilder.Expressions.ParameterExpression parameterExp)
            {
            }
            return SqlExpression.Operate(SqlOperator.Add, SqlExpression.Const("%"), SqlExpression.Operate(SqlOperator.Add, expression, SqlExpression.Const("%")));
        }
        protected virtual ISqlExpression propareStartsLike(ISqlExpression expression)
        {
            if (expression is ConstExpression constExp)
            {
                if (constExp.Value != null && constExp.Value is string)
                {
                    return SqlExpression.Const($"{constExp.Value}%");
                }
            }
            return SqlExpression.Operate(SqlOperator.Add, SqlExpression.Const("%"), SqlExpression.Operate(SqlOperator.Add, expression, SqlExpression.Const("%")));
        }
        protected virtual ISqlExpression propareEndsLike(ISqlExpression expression)
        {
            if (expression is ConstExpression constExp)
            {
                if (constExp.Value != null && constExp.Value is string)
                {
                    return SqlExpression.Const($"%{constExp.Value}");
                }
            }
            return SqlExpression.Operate(SqlOperator.Add, SqlExpression.Const("%"), SqlExpression.Operate(SqlOperator.Add, expression, SqlExpression.Const("%")));
        }
        public StringMethodVisitor() : base()
        {
        }
        public virtual ISqlExpression Contains(MethodCallExpression node, params ISqlExpression[] args)
        {
            return SqlExpression.Operate(
                SqlOperator.Like,
                args[0],
                propareLike(args[1]));
        }
        public virtual ISqlExpression StartsWith(MethodCallExpression node, params ISqlExpression[] args)
        {
            return SqlExpression.Operate(
                SqlOperator.Like,
                args[0],
                propareStartsLike(args[1]));
        }
        public virtual ISqlExpression EndsWith(MethodCallExpression node, params ISqlExpression[] args)
        {
            return SqlExpression.Operate(
                SqlOperator.Like,
                args[0],
                propareEndsLike(args[1]));
        }
        public virtual ISqlExpression ToLower(MethodCallExpression node, params ISqlExpression[] args)
        {
            return SqlExpression.Func(
                SqlOperator.Lower,
                args[0]);
        }
        public virtual ISqlExpression ToUpper(MethodCallExpression node, params ISqlExpression[] args)
        {
            return SqlExpression.Func(
                SqlOperator.Upper,
                args[0]);
        }
        public virtual ISqlExpression IsNullOrEmpty(MethodCallExpression node, params ISqlExpression[] args)
        {
            return SqlExpression.Operate(
                SqlOperator.Or,
                SqlExpression.Operate(SqlOperator.Is, args[0], SysIdentifierExpression.Null),
                SqlExpression.Operate(SqlOperator.Equal, args[0], SqlExpression.Const(""))
                );
        }
        public virtual ISqlExpression Trim(MethodCallExpression node, params ISqlExpression[] args)
        {
            return SqlExpression.Func(
                "Trim",
                args[0]);
        }
        public virtual ISqlExpression Replace(MethodCallExpression node, params ISqlExpression[] args)
        {
            return SqlExpression.Func(
                "REPLACE",
                args);
        }
    }
}
