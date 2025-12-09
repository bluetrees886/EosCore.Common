using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EosCore.Common.Data.SqlBuilder.Expressions
{
    public static class ISqlConditionalExpressionExtensions
    {
        public static T AddCondition<T>(this T expression, BinaryExpression? condition, SqlOperator sqlOperator = SqlOperator.And)
            where T : ISqlConditionalExpression
        {
            if (condition != null)
            {
                if (expression.Condition == null)
                {
                    expression.Condition = condition;
                }
                else
                {
                    if (condition.Left == null)
                    {
                        condition.Left = expression.Condition;
                        expression.Condition = condition;
                    }
                    else if (condition.Right == null)
                    {
                        condition.Right = expression.Condition;
                        expression.Condition = condition;
                    }
                    else
                    {
                        expression.Condition = new BinaryExpression(expression.Condition, condition, sqlOperator);
                    }
                }
            }
            return expression;
        }
        public static T AddConditions<T>(this T expression, IEnumerable<BinaryExpression> conditions, SqlOperator sqlOperator = SqlOperator.And)
            where T : ISqlConditionalExpression
        {
            if (conditions.Any())
            {
                if (expression.Condition == null)
                {
                    expression.Condition = conditions.FirstOrDefault();
                    conditions = conditions.Skip(1);
                }
                foreach (var condition in conditions)
                {
                    if (condition.Left == null)
                    {
                        condition.Left = expression.Condition;
                        expression.Condition = condition;
                    }
                    else if (condition.Right == null)
                    {
                        condition.Right = expression.Condition;
                        expression.Condition = condition;
                    }
                    else
                    {
                        expression.Condition = new BinaryExpression(expression.Condition, condition, sqlOperator);
                    }
                }
            }
            return expression;
        }
        public static T Where<T>(this T expression, SqlOperator sqlOperator, ISqlExpression left, ISqlExpression right)
            where T : ISqlConditionalExpression
        {
            return expression.AddCondition(SqlExpression.Operate(sqlOperator, left, right));
        }
        public static T Where<T>(this T expression, SqlOperator sqlOperator, string left, object right)
            where T : ISqlConditionalExpression
        {
            return expression.AddCondition(SqlExpression.Operate(sqlOperator, left, right));
        }
        public static T Where<T>(this T expression, SqlOperator sqlOperator, params KeyValuePair<string, object?>[] items)
            where T : ISqlConditionalExpression
        {
            foreach (var op in items.Select(w => SqlExpression.Operate(sqlOperator, w.Key, w.Value)))
                expression.AddCondition(op);
            return expression;
        }
        public static T Where<T>(this T expression, SqlOperator sqlOperator, params (string left, object? right)[] items)
            where T : ISqlConditionalExpression
        {
            foreach (var op in items.Select(w => SqlExpression.Operate(sqlOperator, w.left, w.right)))
                expression.AddCondition(op);
            return expression;
        }
    }
}
