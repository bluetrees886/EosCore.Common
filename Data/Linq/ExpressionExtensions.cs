using System;
using System.Collections.Generic;
using System.Linq;
using System.Linq.Expressions;
using System.Text;

namespace EosCore.Common.Data.Linq
{
    public static class ExpressionExtensions
    {
        private static IEnumerable<Expression<Func<T, bool>>> list<T>(Expression<Func<T, bool>> main, params Expression<Func<T, bool>>[] expressions)
        {
            yield return main;
            foreach (var expression in expressions)
            {
                yield return expression;
            }
        }
        private static IEnumerable<Expression> _listBody<T>(IEnumerable<Expression<Func<T, bool>>> expressions)
        {
            foreach (var expression in expressions)
            {
                yield return expression.Body;
            }
        }
        private static Expression<Func<T, bool>> _or<T>(IEnumerable<Expression<Func<T, bool>>> predicates)
        {
            return Expression.Lambda<Func<T, bool>>(_listBody(predicates).Aggregate(Expression.Or), Expression.Parameter(typeof(T)));
        }
        private static Expression<Func<T, bool>> _and<T>(IEnumerable<Expression<Func<T, bool>>> predicates)
        {
            return Expression.Lambda<Func<T, bool>>(_listBody(predicates).Aggregate(Expression.And), Expression.Parameter(typeof(T)));
        }
        public static Expression<Func<T,bool>> Or<T>(this Expression<Func<T, bool>> left, params Expression<Func<T, bool>>[] expressions)
        {
            return _or(list(left, expressions));
        }
        public static Expression<Func<T, bool>> And<T>(this Expression<Func<T, bool>> left, params Expression<Func<T, bool>>[] expressions)
        {
            return _and(list(left, expressions));
        }
    }
}
