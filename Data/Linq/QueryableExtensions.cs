using EosCore.Common.Data.SqlBuilder.Expressions;
using EosCore.Common.Async;
using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using System.Linq.Expressions;
using System.Reflection;
using System.Data.SqlTypes;
using System.Diagnostics.CodeAnalysis;
using System.Xml.Linq;

namespace EosCore.Common.Data.Linq
{
    public static class QueryableExtensions
    {
        private static TResult _executeAsync<TSource, TResult>(MethodInfo operatorMethodInfo, IQueryable<TSource> source, Expression? expression, CancellationToken cancellationToken = default)
        {
            if (source.Provider is IAsyncQueryProvider asyncQueryProvider)
            {
                if (operatorMethodInfo.IsGenericMethod)
                {
                    operatorMethodInfo = ((operatorMethodInfo.GetGenericArguments().Length == 2) ? operatorMethodInfo.MakeGenericMethod(typeof(TSource), typeof(TResult).GetGenericArguments().Single()) : operatorMethodInfo.MakeGenericMethod(typeof(TSource)));
                }

                return asyncQueryProvider.ExecuteAsync<TResult>(Expression.Call(null, operatorMethodInfo,
                    (expression != null) ? new[] { source.Expression, expression } : new[] { source.Expression }), cancellationToken);
            }
            if (source is TResult result)
                return result;
            throw new InvalidOperationException("IQueryable provider is not async.");
        }
        private static TResult _executeLambdaAsync<TSource, TResult>(MethodInfo operatorMethodInfo, IQueryable<TSource> source, LambdaExpression expression, CancellationToken cancellationToken = default)
        {
            return _executeAsync<TSource, TResult>(operatorMethodInfo, source, Expression.Quote(expression), cancellationToken);
        }
        private static TResult _executeAsync<TSource, TResult>(MethodInfo operatorMethodInfo, IQueryable<TSource> source, CancellationToken cancellationToken = default)
        {
            return _executeAsync<TSource, TResult>(operatorMethodInfo, source, null, cancellationToken);
        }
        public static IAsyncEnumerable<TSource> AsAsyncEnumerable<TSource>(this IQueryable<TSource> source)
        {
            if (source is IAsyncEnumerable<TSource> result)
            {
                return result;
            }
            return source.Async();
        }
        public static ValueTask<List<TSource>> ToListAsync<TSource>(this IQueryable<TSource> source, CancellationToken cancellationToken = default)
        {
            return source.AsAsyncEnumerable().ToListAsync(cancellationToken);
        }
        public static ValueTask<TSource[]> ToArrayAsync<TSource>(this IQueryable<TSource> source, CancellationToken cancellationToken = default)
        {
            return source.AsAsyncEnumerable().ToArrayAsync(cancellationToken);
        }
        public static ValueTask<bool> AnyAsync<TSource>(this IQueryable<TSource> source, CancellationToken cancellationToken = default)
        {
            return _executeAsync<TSource, IAsyncEnumerable<bool>>(QueryableMethods.AnyWithoutPredicate, source, cancellationToken).FirstOrDefaultAsync(cancellationToken);
        }
        public static ValueTask<bool> AnyAsync<TSource>(this IQueryable<TSource> source, Expression<Func<TSource, bool>> predicate, CancellationToken cancellationToken = default)
        {
            return _executeLambdaAsync<TSource, IAsyncEnumerable<bool>>(QueryableMethods.AnyWithPredicate, source, predicate, cancellationToken).FirstOrDefaultAsync(cancellationToken);
        }
        public static ValueTask<bool> AllAsync<TSource>(
            this IQueryable<TSource> source,
            Expression<Func<TSource, bool>> predicate,
            CancellationToken cancellationToken = default)
        {
            return _executeLambdaAsync<TSource, IAsyncEnumerable<bool>>(QueryableMethods.All, source, predicate, cancellationToken).FirstOrDefaultAsync(cancellationToken);
        }
        public static ValueTask<int> CountAsync<TSource>(this IQueryable<TSource> source, CancellationToken cancellationToken = default)
        {
            return _executeAsync<TSource, IAsyncEnumerable<int>>(QueryableMethods.CountWithoutPredicate, source, cancellationToken).FirstOrDefaultAsync(cancellationToken);
        }
        public static ValueTask<int> CountAsync<TSource>(this IQueryable<TSource> source, Expression<Func<TSource, bool>> predicate, CancellationToken cancellationToken = default)
        {
            return _executeLambdaAsync<TSource, IAsyncEnumerable<int>>(QueryableMethods.CountWithPredicate, source, predicate, cancellationToken).FirstOrDefaultAsync(cancellationToken);
        }
        public static ValueTask<TSource?> ElementAtAsync<TSource>(
            this IQueryable<TSource> source,
            int index,
            CancellationToken cancellationToken = default)
        {
            return _executeAsync<TSource, IAsyncEnumerable<TSource>>(
                QueryableMethods.ElementAt, source, Expression.Constant(index), cancellationToken).FirstOrDefaultAsync();
        }
        public static ValueTask<TSource?> ElementAtOrDefaultAsync<TSource>(
            this IQueryable<TSource> source,
            int index,
            CancellationToken cancellationToken = default)
        {
            return _executeAsync<TSource, IAsyncEnumerable<TSource>>(
                QueryableMethods.ElementAtOrDefault, source, Expression.Constant(index), cancellationToken).FirstOrDefaultAsync();
        }
        public static ValueTask<TSource?> SingleAsync<TSource>(this IQueryable<TSource> source, CancellationToken cancellationToken = default)
        {
            return _executeAsync<TSource, IAsyncEnumerable<TSource>>(QueryableMethods.SingleWithoutPredicate, source, cancellationToken).FirstOrDefaultAsync(cancellationToken);
        }
        public static ValueTask<TSource?> SingleAsync<TSource>(this IQueryable<TSource> source, Expression<Func<TSource, bool>> predicate, CancellationToken cancellationToken = default(CancellationToken))
        {
            return _executeLambdaAsync<TSource, IAsyncEnumerable<TSource>>(QueryableMethods.SingleWithPredicate, source, predicate, cancellationToken).FirstOrDefaultAsync(cancellationToken);
        }
        public static ValueTask<TSource?> SingleOrDefaultAsync<TSource>(this IQueryable<TSource> source, CancellationToken cancellationToken = default)
        {
            return _executeAsync<TSource, IAsyncEnumerable<TSource>>(QueryableMethods.SingleOrDefaultWithoutPredicate, source, cancellationToken).FirstOrDefaultAsync(cancellationToken);
        }
        public static ValueTask<TSource?> SingleOrDefaultAsync<TSource>(this IQueryable<TSource> source, Expression<Func<TSource, bool>> predicate, CancellationToken cancellationToken = default(CancellationToken))
        {
            return _executeLambdaAsync<TSource, IAsyncEnumerable<TSource>>(QueryableMethods.SingleOrDefaultWithPredicate, source, predicate, cancellationToken).FirstOrDefaultAsync(cancellationToken);
        }
        public static ValueTask<TSource?> FirstAsync<TSource>(this IQueryable<TSource> source, CancellationToken cancellationToken = default)
        {
            return _executeAsync<TSource, IAsyncEnumerable<TSource>>(QueryableMethods.FirstWithoutPredicate, source, cancellationToken).FirstOrDefaultAsync(cancellationToken);
        }
        public static ValueTask<TSource?> FirstAsync<TSource>(this IQueryable<TSource> source, Expression<Func<TSource, bool>> predicate, CancellationToken cancellationToken = default(CancellationToken))
        {
            return _executeLambdaAsync<TSource, IAsyncEnumerable<TSource>>(QueryableMethods.FirstWithPredicate, source, predicate, cancellationToken).FirstOrDefaultAsync(cancellationToken);
        }
        public static ValueTask<TSource?> FirstOrDefaultAsync<TSource>(this IQueryable<TSource> source, CancellationToken cancellationToken = default)
        {
            return _executeAsync<TSource, IAsyncEnumerable<TSource>>(QueryableMethods.FirstOrDefaultWithoutPredicate, source, cancellationToken).FirstOrDefaultAsync(cancellationToken);
        }
        public static ValueTask<TSource?> FirstOrDefaultAsync<TSource>(this IQueryable<TSource> source, Expression<Func<TSource, bool>> predicate, CancellationToken cancellationToken = default(CancellationToken))
        {
            return _executeLambdaAsync<TSource, IAsyncEnumerable<TSource>>(QueryableMethods.FirstOrDefaultWithPredicate, source, predicate, cancellationToken).FirstOrDefaultAsync(cancellationToken);
        }
        public static ValueTask<TSource> LastAsync<TSource>(
            this IQueryable<TSource> source,
            CancellationToken cancellationToken = default)
            => _executeAsync<TSource, IAsyncEnumerable<TSource>>(QueryableMethods.LastWithoutPredicate, source, cancellationToken).LastAsync();
        public static ValueTask<TSource> LastAsync<TSource>(
            this IQueryable<TSource> source,
            Expression<Func<TSource, bool>> predicate,
            CancellationToken cancellationToken = default)
        {
            return _executeLambdaAsync<TSource, IAsyncEnumerable<TSource>>(QueryableMethods.LastWithPredicate, source, predicate, cancellationToken).LastAsync();
        }
        public static ValueTask<TSource?> LastOrDefaultAsync<TSource>(
            this IQueryable<TSource> source,
            CancellationToken cancellationToken = default)
            => _executeAsync<TSource, IAsyncEnumerable<TSource?>>(QueryableMethods.LastOrDefaultWithoutPredicate, source, cancellationToken).LastOrDefaultAsync();
        public static ValueTask<TSource?> LastOrDefaultAsync<TSource>(
            this IQueryable<TSource> source,
            Expression<Func<TSource, bool>> predicate,
            CancellationToken cancellationToken = default)
        {
            return _executeLambdaAsync<TSource, IAsyncEnumerable<TSource?>>(QueryableMethods.LastOrDefaultWithPredicate, source, predicate, cancellationToken).LastOrDefaultAsync();
        }

        public static ValueTask<long> LongCountAsync<TSource>(this IQueryable<TSource> source, CancellationToken cancellationToken = default)
        {
            return _executeAsync<TSource, IAsyncEnumerable<long>>(QueryableMethods.LongCountWithoutPredicate, source, cancellationToken).FirstOrDefaultAsync(cancellationToken);
        }
        public static ValueTask<long> LongCountAsync<TSource>(this IQueryable<TSource> source, Expression<Func<TSource, bool>> predicate, CancellationToken cancellationToken = default)
        {
            return _executeLambdaAsync<TSource, IAsyncEnumerable<long>>(QueryableMethods.LongCountWithPredicate, source, predicate, cancellationToken).FirstOrDefaultAsync(cancellationToken);
        }
        public static ValueTask<TSource?> MinAsync<TSource>(
            this IQueryable<TSource> source,
            CancellationToken cancellationToken = default)
            => _executeAsync<TSource, IAsyncEnumerable<TSource>>(QueryableMethods.MinWithoutSelector, source, cancellationToken).FirstOrDefaultAsync();
        public static ValueTask<TResult?> MinAsync<TSource, TResult>(
            this IQueryable<TSource> source,
            Expression<Func<TSource, TResult>> selector,
            CancellationToken cancellationToken = default)
        {
            return _executeLambdaAsync<TSource, IAsyncEnumerable<TResult>>(QueryableMethods.MinWithSelector, source, selector, cancellationToken).FirstOrDefaultAsync();
        }
        public static ValueTask<TSource?> MaxAsync<TSource>(
            this IQueryable<TSource> source,
            CancellationToken cancellationToken = default)
            => _executeAsync<TSource, IAsyncEnumerable<TSource>>(QueryableMethods.MaxWithoutSelector, source, cancellationToken).FirstOrDefaultAsync();
        public static ValueTask<TResult?> MaxAsync<TSource, TResult>(
            this IQueryable<TSource> source,
            Expression<Func<TSource, TResult>> selector,
            CancellationToken cancellationToken = default)
        {
            return _executeLambdaAsync<TSource, IAsyncEnumerable<TResult>>(QueryableMethods.MaxWithSelector, source, selector, cancellationToken).FirstOrDefaultAsync();
        }
        public static ValueTask<decimal> SumAsync(
            this IQueryable<decimal> source,
            CancellationToken cancellationToken = default)
            => _executeAsync<decimal, IAsyncEnumerable<decimal>>(QueryableMethods.GetSumWithoutSelector(typeof(decimal)), source, cancellationToken).FirstOrDefaultAsync();
        public static ValueTask<decimal?> SumAsync(
            this IQueryable<decimal?> source,
            CancellationToken cancellationToken = default)
            => _executeAsync<decimal?, IAsyncEnumerable<decimal?>>(QueryableMethods.GetSumWithoutSelector(typeof(decimal?)), source, cancellationToken).FirstOrDefaultAsync();
        public static ValueTask<float> SumAsync(
            this IQueryable<float> source,
            CancellationToken cancellationToken = default)
            => _executeAsync<float, IAsyncEnumerable<float>>(QueryableMethods.GetSumWithoutSelector(typeof(float)), source, cancellationToken).FirstOrDefaultAsync();
        public static ValueTask<float?> SumAsync(
            this IQueryable<float?> source,
            CancellationToken cancellationToken = default)
            => _executeAsync<float?, IAsyncEnumerable<float?>>(QueryableMethods.GetSumWithoutSelector(typeof(float?)), source, cancellationToken).FirstOrDefaultAsync();
        public static ValueTask<int> SumAsync(
            this IQueryable<int> source,
            CancellationToken cancellationToken = default)
            => _executeAsync<int, IAsyncEnumerable<int>>(QueryableMethods.GetSumWithoutSelector(typeof(int)), source, cancellationToken).FirstOrDefaultAsync();
        public static ValueTask<int?> SumAsync(
            this IQueryable<int?> source,
            CancellationToken cancellationToken = default)
            => _executeAsync<int?, IAsyncEnumerable<int?>>(QueryableMethods.GetSumWithoutSelector(typeof(int?)), source, cancellationToken).FirstOrDefaultAsync();
        public static ValueTask<long> SumAsync(
            this IQueryable<long> source,
            CancellationToken cancellationToken = default)
            => _executeAsync<long, IAsyncEnumerable<long>>(QueryableMethods.GetSumWithoutSelector(typeof(long)), source, cancellationToken).FirstOrDefaultAsync();
        public static ValueTask<long?> SumAsync(
            this IQueryable<long?> source,
            CancellationToken cancellationToken = default)
            => _executeAsync<long?, IAsyncEnumerable<long?>>(QueryableMethods.GetSumWithoutSelector(typeof(long?)), source, cancellationToken).FirstOrDefaultAsync();
        public static ValueTask<double> SumAsync(
            this IQueryable<double> source,
            CancellationToken cancellationToken = default)
            => _executeAsync<double, IAsyncEnumerable<double>>(QueryableMethods.GetSumWithoutSelector(typeof(double)), source, cancellationToken).FirstOrDefaultAsync();
        public static ValueTask<double?> SumAsync(
            this IQueryable<double?> source,
            CancellationToken cancellationToken = default)
            => _executeAsync<double?, IAsyncEnumerable<double?>>(QueryableMethods.GetSumWithoutSelector(typeof(double?)), source, cancellationToken).FirstOrDefaultAsync();
        public static ValueTask<decimal> SumAsync<TSource>(
            this IQueryable<TSource> source,
            Expression<Func<TSource, decimal>> selector,
            CancellationToken cancellationToken = default)
        {
            return _executeLambdaAsync<TSource, IAsyncEnumerable<decimal>>(QueryableMethods.GetSumWithSelector(typeof(decimal)), source, selector, cancellationToken).FirstOrDefaultAsync();
        }
        public static ValueTask<decimal?> SumAsync<TSource>(
            this IQueryable<TSource> source,
            Expression<Func<TSource, decimal?>> selector,
            CancellationToken cancellationToken = default)
        {
            return _executeLambdaAsync<TSource, IAsyncEnumerable<decimal?>>(QueryableMethods.GetSumWithSelector(typeof(decimal?)), source, selector, cancellationToken).FirstOrDefaultAsync();
        }
        public static ValueTask<int> SumAsync<TSource>(
            this IQueryable<TSource> source,
            Expression<Func<TSource, int>> selector,
            CancellationToken cancellationToken = default)
        {
            return _executeLambdaAsync<TSource, IAsyncEnumerable<int>>(QueryableMethods.GetSumWithSelector(typeof(int)), source, selector, cancellationToken).FirstOrDefaultAsync();
        }
        public static ValueTask<int?> SumAsync<TSource>(
            this IQueryable<TSource> source,
            Expression<Func<TSource, int?>> selector,
            CancellationToken cancellationToken = default)
        {
            return _executeLambdaAsync<TSource, IAsyncEnumerable<int?>>(QueryableMethods.GetSumWithSelector(typeof(int?)), source, selector, cancellationToken).FirstOrDefaultAsync();
        }
        public static ValueTask<long> SumAsync<TSource>(
            this IQueryable<TSource> source,
            Expression<Func<TSource, long>> selector,
            CancellationToken cancellationToken = default)
        {
            return _executeLambdaAsync<TSource, IAsyncEnumerable<long>>(QueryableMethods.GetSumWithSelector(typeof(long)), source, selector, cancellationToken).FirstOrDefaultAsync();
        }
        public static ValueTask<long?> SumAsync<TSource>(
            this IQueryable<TSource> source,
            Expression<Func<TSource, long?>> selector,
            CancellationToken cancellationToken = default)
        {
            return _executeLambdaAsync<TSource, IAsyncEnumerable<long?>>(QueryableMethods.GetSumWithSelector(typeof(long?)), source, selector, cancellationToken).FirstOrDefaultAsync();
        }
        public static ValueTask<float> SumAsync<TSource>(
            this IQueryable<TSource> source,
            Expression<Func<TSource, float>> selector,
            CancellationToken cancellationToken = default)
        {
            return _executeLambdaAsync<TSource, IAsyncEnumerable<float>>(QueryableMethods.GetSumWithSelector(typeof(float)), source, selector, cancellationToken).FirstOrDefaultAsync();
        }
        public static ValueTask<float?> SumAsync<TSource>(
            this IQueryable<TSource> source,
            Expression<Func<TSource, float?>> selector,
            CancellationToken cancellationToken = default)
        {
            return _executeLambdaAsync<TSource, IAsyncEnumerable<float?>>(QueryableMethods.GetSumWithSelector(typeof(float?)), source, selector, cancellationToken).FirstOrDefaultAsync();
        }
        public static ValueTask<double> SumAsync<TSource>(
            this IQueryable<TSource> source,
            Expression<Func<TSource, double>> selector,
            CancellationToken cancellationToken = default)
        {
            return _executeLambdaAsync<TSource, IAsyncEnumerable<double>>(QueryableMethods.GetSumWithSelector(typeof(double)), source, selector, cancellationToken).FirstOrDefaultAsync();
        }
        public static ValueTask<double?> SumAsync<TSource>(
            this IQueryable<TSource> source,
            Expression<Func<TSource, double?>> selector,
            CancellationToken cancellationToken = default)
        {
            return _executeLambdaAsync<TSource, IAsyncEnumerable<double?>>(QueryableMethods.GetSumWithSelector(typeof(double?)), source, selector, cancellationToken).FirstOrDefaultAsync();
        }
        public static ValueTask<decimal> AverageAsync(
            this IQueryable<decimal> source,
            CancellationToken cancellationToken = default)
            => _executeAsync<decimal, IAsyncEnumerable<decimal>>(QueryableMethods.GetAverageWithoutSelector(typeof(decimal)), source, cancellationToken).FirstOrDefaultAsync();
        public static ValueTask<decimal?> AverageAsync(
            this IQueryable<decimal?> source,
            CancellationToken cancellationToken = default)
            => _executeAsync<decimal?, IAsyncEnumerable<decimal?>>(QueryableMethods.GetAverageWithoutSelector(typeof(decimal?)), source, cancellationToken).FirstOrDefaultAsync();
        public static ValueTask<double> AverageAsync(
            this IQueryable<int> source,
            CancellationToken cancellationToken = default)
            => _executeAsync<int, IAsyncEnumerable<double>>(QueryableMethods.GetAverageWithoutSelector(typeof(int)), source, cancellationToken).FirstOrDefaultAsync();
        public static ValueTask<double?> AverageAsync(
            this IQueryable<int?> source,
            CancellationToken cancellationToken = default)
            => _executeAsync<int?, IAsyncEnumerable<double?>>(QueryableMethods.GetAverageWithoutSelector(typeof(int?)), source, cancellationToken).FirstOrDefaultAsync();
        public static ValueTask<double> AverageAsync(
            this IQueryable<long> source,
            CancellationToken cancellationToken = default)
            => _executeAsync<long, IAsyncEnumerable<double>>(QueryableMethods.GetAverageWithoutSelector(typeof(long)), source, cancellationToken).FirstOrDefaultAsync();
        public static ValueTask<double?> AverageAsync(
            this IQueryable<long?> source,
            CancellationToken cancellationToken = default)
            => _executeAsync<long?, IAsyncEnumerable<double?>>(QueryableMethods.GetAverageWithoutSelector(typeof(long?)), source, cancellationToken).FirstOrDefaultAsync();
        public static ValueTask<float> AverageAsync(
            this IQueryable<float> source,
            CancellationToken cancellationToken = default)
            => _executeAsync<float, IAsyncEnumerable<float>>(QueryableMethods.GetAverageWithoutSelector(typeof(float)), source, cancellationToken).FirstOrDefaultAsync();
        public static ValueTask<float?> AverageAsync(
            this IQueryable<float?> source,
            CancellationToken cancellationToken = default)
            => _executeAsync<float?, IAsyncEnumerable<float?>>(QueryableMethods.GetAverageWithoutSelector(typeof(float?)), source, cancellationToken).FirstOrDefaultAsync();
        public static ValueTask<double> AverageAsync(
            this IQueryable<double> source,
            CancellationToken cancellationToken = default)
            => _executeAsync<double, IAsyncEnumerable<double>>(QueryableMethods.GetAverageWithoutSelector(typeof(double)), source, cancellationToken).FirstOrDefaultAsync();
        public static ValueTask<double?> AverageAsync(
            this IQueryable<double?> source,
            CancellationToken cancellationToken = default)
            => _executeAsync<double?, IAsyncEnumerable<double?>>(QueryableMethods.GetAverageWithoutSelector(typeof(double?)), source, cancellationToken).FirstOrDefaultAsync();
        public static ValueTask<decimal> AverageAsync<TSource>(
            this IQueryable<TSource> source,
            Expression<Func<TSource, decimal>> selector,
            CancellationToken cancellationToken = default)
        {
            return _executeLambdaAsync<TSource, IAsyncEnumerable<decimal>>(QueryableMethods.GetAverageWithSelector(typeof(decimal)), source, selector, cancellationToken).FirstOrDefaultAsync();
        }
        public static ValueTask<decimal?> AverageAsync<TSource>(
            this IQueryable<TSource> source,
            Expression<Func<TSource, decimal?>> selector,
            CancellationToken cancellationToken = default)
        {
            return _executeLambdaAsync<TSource, IAsyncEnumerable<decimal?>>(QueryableMethods.GetAverageWithSelector(typeof(decimal?)), source, selector, cancellationToken).FirstOrDefaultAsync();
        }
        public static ValueTask<double> AverageAsync<TSource>(
            this IQueryable<TSource> source,
            Expression<Func<TSource, int>> selector,
            CancellationToken cancellationToken = default)
        {
            return _executeLambdaAsync<TSource, IAsyncEnumerable<double>>(QueryableMethods.GetAverageWithSelector(typeof(int)), source, selector, cancellationToken).FirstOrDefaultAsync();
        }
        public static ValueTask<double?> AverageAsync<TSource>(
            this IQueryable<TSource> source,
            Expression<Func<TSource, int?>> selector,
            CancellationToken cancellationToken = default)
        {
            return _executeLambdaAsync<TSource, IAsyncEnumerable<double?>>(QueryableMethods.GetAverageWithSelector(typeof(int?)), source, selector, cancellationToken).FirstOrDefaultAsync();
        }
        public static ValueTask<double> AverageAsync<TSource>(
            this IQueryable<TSource> source,
            Expression<Func<TSource, long>> selector,
            CancellationToken cancellationToken = default)
        {
            return _executeLambdaAsync<TSource, IAsyncEnumerable<double>>(QueryableMethods.GetAverageWithSelector(typeof(long)), source, selector, cancellationToken).FirstOrDefaultAsync();
        }
        public static ValueTask<double?> AverageAsync<TSource>(
            this IQueryable<TSource> source,
            Expression<Func<TSource, long?>> selector,
            CancellationToken cancellationToken = default)
        {
            return _executeLambdaAsync<TSource, IAsyncEnumerable<double?>>(QueryableMethods.GetAverageWithSelector(typeof(long?)), source, selector, cancellationToken).FirstOrDefaultAsync();
        }
        public static ValueTask<float> AverageAsync<TSource>(
            this IQueryable<TSource> source,
            Expression<Func<TSource, float>> selector,
            CancellationToken cancellationToken = default)
        {
            return _executeLambdaAsync<TSource, IAsyncEnumerable<float>>(QueryableMethods.GetAverageWithSelector(typeof(float)), source, selector, cancellationToken).FirstOrDefaultAsync();
        }
        public static ValueTask<float?> AverageAsync<TSource>(
            this IQueryable<TSource> source,
            Expression<Func<TSource, float?>> selector,
            CancellationToken cancellationToken = default)
        {
            return _executeLambdaAsync<TSource, IAsyncEnumerable<float?>>(QueryableMethods.GetAverageWithSelector(typeof(float?)), source, selector, cancellationToken).FirstOrDefaultAsync();
        }
        public static ValueTask<double> AverageAsync<TSource>(
            this IQueryable<TSource> source,
            Expression<Func<TSource, double>> selector,
            CancellationToken cancellationToken = default)
        {
            return _executeLambdaAsync<TSource, IAsyncEnumerable<double>>(QueryableMethods.GetAverageWithSelector(typeof(double)), source, selector, cancellationToken).FirstOrDefaultAsync();
        }
        public static ValueTask<double?> AverageAsync<TSource>(
            this IQueryable<TSource> source,
            Expression<Func<TSource, double?>> selector,
            CancellationToken cancellationToken = default)
        {
            return _executeLambdaAsync<TSource, IAsyncEnumerable<double?>>(QueryableMethods.GetAverageWithSelector(typeof(double?)), source, selector, cancellationToken).FirstOrDefaultAsync();
        }
        public static ValueTask<bool> ContainsAsync<TSource>(
            this IQueryable<TSource> source,
            TSource item,
            CancellationToken cancellationToken = default)
            => _executeAsync<TSource, IAsyncEnumerable<bool>>(
                QueryableMethods.Contains,
                source,
                Expression.Constant(item, typeof(TSource)),
                cancellationToken).FirstOrDefaultAsync();

        public static ValueTask<Dictionary<TKey, TElement>> ToDictionaryAsync<TSource, TKey, TElement>(
            this IQueryable<TSource> source,
            Func<TSource, TKey> keySelector,
            Func<TSource, TElement> elementSelector,
            CancellationToken cancellationToken = default)
            where TKey : notnull
           => source.AsAsyncEnumerable().ToDictionaryAsync(keySelector, elementSelector, cancellationToken);
        public static ValueTask<Dictionary<TKey, TSource>> ToDictionaryAsync<TSource, TKey>(
            this IQueryable<TSource> source,
            Func<TSource, TKey> keySelector,
            CancellationToken cancellationToken = default)
            where TKey : notnull
           => source.AsAsyncEnumerable().ToDictionaryAsync(keySelector, cancellationToken);
        public static ValueTask<Dictionary<TKey, TElement>> ToDictionaryAsync<TSource, TKey, TElement>(
            this IQueryable<TSource> source,
            Func<TSource, TKey> keySelector,
            Func<TSource, TElement> elementSelector,
            IEqualityComparer<TKey>? comparer,
            CancellationToken cancellationToken = default)
            where TKey : notnull
           => source.AsAsyncEnumerable().ToDictionaryAsync(keySelector, elementSelector, comparer, cancellationToken);

        public static ValueTask ForEachAsync<T>(
        this IQueryable<T> source,
        Action<T> action,
        CancellationToken cancellationToken = default)
            => source.AsAsyncEnumerable().ForEachAsync(action, cancellationToken);

        public static ISqlExpression Build(this IQueryable source)
        {
            if (source.Provider is ISqlQueryProvider sqlQueryProvider)
            {
                return sqlQueryProvider.BuildSql(source.Expression);
            }
            throw new NotSupportedException();
        }
        public static bool TryBuild(this IQueryable source, [NotNullWhen(true)] out ISqlExpression? sqlExpression)
        {
            if (source.Provider is ISqlQueryProvider sqlQueryProvider)
            {
                sqlExpression = sqlQueryProvider.BuildSql(source.Expression);
                return true;
            }
            sqlExpression = null;
            return false;
        }
    }
}
