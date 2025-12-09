using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using System.Xml.Linq;

namespace EosCore.Common.Async
{
#if NET10_0_OR_GREATER
    public static class AsyncEnumerableExtensions
    {
        public static async IAsyncEnumerable<T> Async<T>(this IEnumerable<T> items)
        {
            await ValueTask.CompletedTask;
            foreach (var item in items)
                yield return item;
        }
        public static async ValueTask ForEachAsync<T>(
                this IAsyncEnumerable<T> source,
                Action<T> action,
                CancellationToken cancellationToken = default)
        {
            await foreach (var item in source.WithCancellation(cancellationToken).ConfigureAwait(false))
                action(item);
        }
        public static ValueTask<Dictionary<TKey, TSource>> ToDictionaryAsync<TSource, TKey>(
            this IAsyncEnumerable<TSource> source,
            Func<TSource, TKey> keySelector,
            CancellationToken cancellationToken = default)
            where TKey : notnull
            => System.Linq.AsyncEnumerable.ToDictionaryAsync(source, keySelector, e => e, comparer: null, cancellationToken);
        public static ValueTask<Dictionary<TKey, TSource>> ToDictionaryAsync<TSource, TKey>(
            this IAsyncEnumerable<TSource> source,
            Func<TSource, TKey> keySelector,
            IEqualityComparer<TKey> comparer,
            CancellationToken cancellationToken = default)
            where TKey : notnull
            => System.Linq.AsyncEnumerable.ToDictionaryAsync(source, keySelector, ele => ele, comparer, cancellationToken);
        public static ValueTask<Dictionary<TKey, TElement>> ToDictionaryAsync<TSource, TKey, TElement>(
            this IAsyncEnumerable<TSource> source,
            Func<TSource, TKey> keySelector,
            Func<TSource, TElement> elementSelector,
            CancellationToken cancellationToken = default)
            where TKey : notnull
            => System.Linq.AsyncEnumerable.ToDictionaryAsync(source, keySelector, elementSelector, comparer: null, cancellationToken);
    }
#else
    public static class AsyncEnumerableExtensions
    {
        public static async IAsyncEnumerable<T> Async<T>(this IEnumerable<T> items)
        {
            await ValueTask.CompletedTask;
            foreach (var item in items)
                yield return item;
        }
        public static async ValueTask<List<T>> ToListAsync<T>(this IAsyncEnumerable<T> items, CancellationToken cancellationToken = default)
        {
            var results = new List<T>();
            await foreach (var item in items.WithCancellation(cancellationToken).ConfigureAwait(false))
                results.Add(item);
            return results;
        }
        //private const int _arrrayIncreaseStep = 16;
        private const int _arrrayIniLen = 64;
        public static async ValueTask<T[]> ToArrayAsync<T>(this IAsyncEnumerable<T> items, CancellationToken cancellationToken = default)
        {
            int index = 0;
            var results = new T[_arrrayIniLen];
            await foreach (var item in items.WithCancellation(cancellationToken).ConfigureAwait(false))
            {
                results[index] = item;
                index++;
                var len = results.Length;
                if (index >= len)
                {
                    len = index + len + len;
                    if (len > Array.MaxLength)
                        len = Array.MaxLength;
                    Array.Resize(ref results, len);
                }
            }
            Array.Resize(ref results, index);
            return results;
        }
        public static async ValueTask<bool> AnyAsync<T>(this IAsyncEnumerable<T> items, CancellationToken cancellationToken = default)
        {
            if (items == null)
                throw new ArgumentNullException(nameof(items));
            await foreach (var _ in items.WithCancellation(cancellationToken).ConfigureAwait(false))
                return true;
            return false;
        }
        public static async ValueTask<int> CountAsync<T>(this IAsyncEnumerable<T> items, CancellationToken cancellationToken = default)
        {
            if (items == null)
                throw new ArgumentNullException(nameof(items));
            int count = 0;
            await foreach (var _ in items.WithCancellation(cancellationToken).ConfigureAwait(false))
                count++;
            return count;
        }
        public static async ValueTask<T?> FirstOrDefaultAsync<T>(this IAsyncEnumerable<T> items, CancellationToken cancellationToken = default)
        {
            if (items == null)
                throw new ArgumentNullException(nameof(items));
            await foreach (var item in items.WithCancellation(cancellationToken).ConfigureAwait(false))
                return item;
            return default;
        }
        public static async ValueTask<T?> LastOrDefaultAsync<T>(this IAsyncEnumerable<T> items, CancellationToken cancellationToken = default)
        {
            if (items == null)
                throw new ArgumentNullException(nameof(items));
            T? item = default;
            await foreach (var it in items.WithCancellation(cancellationToken).ConfigureAwait(false))
                item = it;
            return item;
        }
        public static async ValueTask<T> LastAsync<T>(this IAsyncEnumerable<T> items, CancellationToken cancellationToken = default)
        {
            if (items == null)
                throw new ArgumentNullException(nameof(items));
            T? item = default;
            bool hasValue = false;
            await foreach (var it in items.WithCancellation(cancellationToken).ConfigureAwait(false))
            {
                hasValue = true;
                item = it;
            }
            if (!hasValue)
                throw new InvalidOperationException("The items sequence is empty");
            return item!;
        }
        public static async ValueTask<T?> SingleOrDefaultAsync<T>(this IAsyncEnumerable<T> items, CancellationToken cancellationToken = default)
        {
            if (items == null)
                throw new ArgumentNullException(nameof(items));
            T? result = default;
            bool visited = false;
            await foreach (var item in items.WithCancellation(cancellationToken).ConfigureAwait(false))
            {
                if (visited)
                    throw new InvalidOperationException("The items sequence contains more than one element.");
                visited = true;
                result = item;
            }
            return result;
        }
        public static async ValueTask<T> FirstAsync<T>(this IAsyncEnumerable<T> items, CancellationToken cancellationToken = default)
        {
            if (items == null)
                throw new ArgumentNullException(nameof(items));
            await foreach (var item in items.WithCancellation(cancellationToken).ConfigureAwait(false))
                return item;
            throw new InvalidOperationException("The items sequence is empty");
        }
        public static async ValueTask<T> SingleAsync<T>(this IAsyncEnumerable<T> items, CancellationToken cancellationToken = default)
        {
            if (items == null)
                throw new ArgumentNullException(nameof(items));
            T? result = default;
            bool visited = false;
            await foreach (var item in items.WithCancellation(cancellationToken).ConfigureAwait(false))
            {
                if (visited)
                    throw new InvalidOperationException("The items sequence contains more than one element.");
                visited = true;
                result = item;
            }
            if (!visited)
                throw new InvalidOperationException("The items sequence is empty");
#pragma warning disable CS8603 // 可能返回 null 引用。
            return result;
#pragma warning restore CS8603 // 可能返回 null 引用。
        }
        public static async IAsyncEnumerable<TResult> Select<TSource, TResult>(this IAsyncEnumerable<TSource> source, Func<TSource, TResult> selector)
        {
            await foreach (var item in source)
            {
                yield return selector(item);
            }
        }
        public static ValueTask<Dictionary<TKey, TSource>> ToDictionaryAsync<TSource, TKey>(
            this IAsyncEnumerable<TSource> source,
            Func<TSource, TKey> keySelector,
            CancellationToken cancellationToken = default)
            where TKey : notnull
            => ToDictionaryAsync(source, keySelector, e => e, comparer: null, cancellationToken);
        public static ValueTask<Dictionary<TKey, TSource>> ToDictionaryAsync<TSource, TKey>(
            this IAsyncEnumerable<TSource> source,
            Func<TSource, TKey> keySelector,
            IEqualityComparer<TKey> comparer,
            CancellationToken cancellationToken = default)
            where TKey : notnull
            => ToDictionaryAsync(source, keySelector, ele => ele, comparer, cancellationToken);
        public static ValueTask<Dictionary<TKey, TElement>> ToDictionaryAsync<TSource, TKey, TElement>(
            this IAsyncEnumerable<TSource> source,
            Func<TSource, TKey> keySelector,
            Func<TSource, TElement> elementSelector,
            CancellationToken cancellationToken = default)
            where TKey : notnull
            => ToDictionaryAsync(source, keySelector, elementSelector, comparer: null, cancellationToken);
        public static async ValueTask<Dictionary<TKey, TElement>> ToDictionaryAsync<TSource, TKey, TElement>(
            this IAsyncEnumerable<TSource> source,
            Func<TSource, TKey> keySelector,
            Func<TSource, TElement> elementSelector,
            IEqualityComparer<TKey>? comparer,
            CancellationToken cancellationToken = default)
            where TKey : notnull
        {
            var dic = new Dictionary<TKey, TElement>(comparer);
            await foreach (var item in source.WithCancellation(cancellationToken).ConfigureAwait(false))
            {
                dic.Add(keySelector(item), elementSelector(item));
            }
            return dic;
        }
        public static async ValueTask ForEachAsync<T>(
                this IAsyncEnumerable<T> source,
                Action<T> action,
                CancellationToken cancellationToken = default)
        {
            await foreach (var item in source.WithCancellation(cancellationToken).ConfigureAwait(false))
                action(item);
        }
    }
#endif
}
