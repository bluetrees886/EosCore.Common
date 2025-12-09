using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EosCore.Common.Data.SqlBuilder.Expressions
{
    public static class GroupByExpressionExtensions
    {
        public static GroupByExpression AddItem(this GroupByExpression expression, params ISqlExpression[] items)
        {
            expression.AddRange(items);
            return expression;
        }
        public static GroupByExpression AddItem(this GroupByExpression expression, params string[] fields)
        {
            expression.AddRange(fields.Select(it => SqlExpression.Identifier(it)));
            return expression;
        }

        public static GroupByExpression AddHaving(this GroupByExpression expression, BinaryExpression condition, SqlOperator sqlOperator = SqlOperator.And)
        {
            expression.Having ??= SqlExpression.HavingFilter();
            expression.Having.AddCondition(condition, sqlOperator);
            return expression;
        }
        public static GroupByExpression AndHaving(this GroupByExpression expression, params BinaryExpression[] conditions)
        {
            expression.Having ??= SqlExpression.HavingFilter();
            foreach (var condition in conditions)
                expression.Having.AddCondition(condition, SqlOperator.And);
            return expression;
        }
        public static GroupByExpression OrHaving(this GroupByExpression expression, params BinaryExpression[] conditions)
        {
            expression.Having ??= SqlExpression.HavingFilter();
            foreach (var condition in conditions)
                expression.Having.AddCondition(condition, SqlOperator.Or);
            return expression;
        }
    }
}
