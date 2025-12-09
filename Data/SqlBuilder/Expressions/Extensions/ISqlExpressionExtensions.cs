using EosCore.Common.Data.Linq.Expressions;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Linq.Expressions;
using System.Text;
using System.Threading.Tasks;

namespace EosCore.Common.Data.SqlBuilder.Expressions
{
    public static class ISqlExpressionExtensions
    {
        public static ISqlExpression Unproxy(this ISqlExpression expression)
        {
            ISqlExpression inner = expression;
            while (inner is ISqlExpressionProxy proxy)
                inner = proxy.GetInner();
            return inner;
        }
        public static IEnumerable<ISqlExpression> AllParts(this ISqlExpression expression)
        {
            //这里先返回原始表达式，再解除代理去遍历，原因是代理不是IPartableExpression，
            //直接返回代理对象因为代理对象才实现有效接口，例如IInheritedExpression
            yield return expression;
            var exp = expression.Unproxy();
            if (exp is IPartableExpression partable)
            {
                foreach (var item in partable.ListParts())
                {
                    foreach (var pitem in AllParts(item))
                        yield return pitem;
                }
            }
        }
        public static IEnumerable<ISqlExpression> Expand(this ISqlExpression expression)
        {
            if (expression is IEnumerable<ISqlExpression> enumerable)
                foreach (var item in Expand(enumerable))
                    yield return item;
            else
                yield return expression;
        }
        public static IEnumerable<ISqlExpression> Expand(this IEnumerable<ISqlExpression> expressions)
        {
            foreach (var expression in expressions)
            {
                foreach (var item in Expand(expression))
                    yield return item;
            }
        }
        public static SelectExpression ConfirmSelect(this ISqlExpression expression)
        {
            if (expression is SelectExpression sel)
                return sel;
            return Select(expression);
        }
        public static SelectExpression ConfirmSelect(this ISqlExpression expression, Func<SelectExpression, bool> filter)
        {
            if (expression is SelectExpression sel && filter(sel))
                return sel;
            return Select(expression);
        }
        public static BinaryExpression Quote(this ISqlExpression expression)
            => SqlExpression.Quote(expression);
        public static SelectExpression Select(this ISqlExpression expression)
            => SqlExpression.Select(expression);
        public static SelectExpression Select(this ISqlExpression expression, params string[] fields)
            => SqlExpression.Select(expression, fields);
        public static SelectExpression Select(this ISqlExpression expression, params NamedExpression[] fields)
            => SqlExpression.Select(expression, fields);
        public static SelectExpression SelectWhere(this ISqlExpression expression, SqlOperator sqlOperator, SqlExpression left, SqlExpression right)
            => SelectWhere(expression, SqlExpression.Operate(sqlOperator, left, right));
        public static SelectExpression SelectWhere(this ISqlExpression expression, SqlOperator sqlOperator, string left, object? right)
            => SelectWhere(expression, SqlExpression.Operate(sqlOperator, left, right));
        public static SelectExpression SelectWhere(this ISqlExpression expression, SqlOperator sqlOperator, params KeyValuePair<string, object?>[] items)
            => SelectWhere(expression, items.Select(w => SqlExpression.Operate(sqlOperator, w.Key, w.Value)).ToArray());
        public static SelectExpression SelectWhere(this ISqlExpression expression, SqlOperator sqlOperator, params (string Key, object? Value)[] items)
            => SelectWhere(expression, items.Select(w => SqlExpression.Operate(sqlOperator, w.Key, w.Value)).ToArray());
        public static SelectExpression SelectWhere(this ISqlExpression expression, params BinaryExpression[] conditions) => Select(expression).AddConditions(conditions);

        public static SelectExpression Skip(this ISqlExpression expression, decimal count)
        {
            var ret = ConfirmSelect(expression, sel => sel.Offset.IsNullOrEmpty() && sel.Top.IsNullOrEmpty());
            ret.Offset = new OffsetFilter(count);
            return ret;
        }
        public static SelectExpression Skip(this ISqlExpression expression, ISqlExpression count)
        {
            var ret = ConfirmSelect(expression, sel => sel.Offset.IsNullOrEmpty() && sel.Top.IsNullOrEmpty());
            ret.Offset = new OffsetFilter(count);
            return ret;
        }
        public static SelectExpression Take(this ISqlExpression expression, ISqlExpression value, TopFilterType type = TopFilterType.Count)
        {
            var ret = ConfirmSelect(expression);
            if (value is ConstExpression constValue)
            {
                var innerValue = constValue.Value;
                if (innerValue is Range rangeValue)
                    return Take(expression, rangeValue, type);
                else if (innerValue != null)
                    return Take(expression, Convert.ToDecimal(innerValue), type);
            }
            return ret;
        }
        public static SelectExpression Take(this ISqlExpression expression, decimal count, TopFilterType type = TopFilterType.Count)
        {
            var ret = ConfirmSelect(expression, sel => sel.Top.IsNullOrEmpty());
            ret.Top = new TopFilter(count, type);
            return ret;
        }
        public static SelectExpression Take(this ISqlExpression expression, Range range, TopFilterType type = TopFilterType.Count)
        {
            var ret = ConfirmSelect(expression, sel => sel.Top.IsNullOrEmpty() && sel.Offset.IsNullOrEmpty());
            ret.Top = new TopFilter(range.End.Value - range.Start.Value, type);
            ret.Offset = new OffsetFilter(range.Start.Value);
            return ret;
        }
        public static SelectExpression Distinct(this ISqlExpression expression)
        {
            var ret = ConfirmSelect(expression);
            ret.Unique = UniqueFilter.Value;
            return ret;
        }
        public static ParenthesizeExpression<T> Parenthesize<T>(this T? expression)
            where T : ISqlExpression
        {
            return new ParenthesizeExpression<T>() { Expression = expression };
        }
    }
}
