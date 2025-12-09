using EosCore.Common.Async;
using EosCore.Common.Data.Linq.Expressions;
using EosCore.Common.Data.SqlBuilder.Base;
using System;
using System.Collections;
using System.Collections.Generic;
using System.Data;
using System.Data.Common;
using System.Diagnostics.CodeAnalysis;
using System.Linq;
using System.Reflection;
using System.Runtime.CompilerServices;
using System.Text;
using System.Threading;
using System.Threading.Tasks;

namespace EosCore.Common.Data.SqlBuilder.Expressions
{
    using DynamicObjectEnumerable = IEnumerable<dynamic>;
    using DynamicObjectSet = IEnumerable<IEnumerable<dynamic>>;
    public static class SqlExpressionExtensions
    {
        struct SingleIterator<T> : IEnumerator<T>
        {
            private bool _first;
            private T _value;

            public T Current => _value;

            object? IEnumerator.Current => _value;
            public bool MoveNext()
            {
                var tfirst = _first;
                _first = false;
                return tfirst;
            }

            public void Reset()
            {
                _first = true;
            }
            public void Dispose()
            {
                _first = true;
            }
            public SingleIterator(T value)
            {
                _first = true;
                _value = value;
            }
        }
        struct SingleEnumerable<T> : IEnumerable<T>
        {
            public T Value;

            public IEnumerator<T> GetEnumerator() => new SingleIterator<T>(Value);

            IEnumerator IEnumerable.GetEnumerator() => new SingleIterator<T>(Value);

            public SingleEnumerable(T value)
            {
                Value = value;
            }
        }
        private static IEnumerable<T> _toEnumerable<T>(T value) => new SingleEnumerable<T>(value);
        private static DynamicObjectSet _getListSet(object? value)
        {
            if (value != null)
            {
                if (value is DynamicObjectSet items)
                    return items;
                if (value is DynamicObjectEnumerable item)
                    return _toEnumerable(item);
                return _toEnumerable(_toEnumerable(value));
            }
            return Enumerable.Empty<DynamicObjectEnumerable>();
        }
        private static bool _trySelectDataDynamic(ISqlExpression expression, IDataAccessor dataAccessor, [NotNullWhen(true)] out DynamicObjectSet? items)
        {
            if (expression is ISqlDataExpression dataExpression)
            {
                items = _getListSet(dataExpression.ConfirmData(dataAccessor));
                return true;
            }
            items = default;
            return false;
        }
        private static IEnumerable<T> _getList<T>(object? value)
        {
            if (value != null)
            {
                if (value is IEnumerable<T> items)
                    return items;
                return _toEnumerable((T)value);
            }
            return Enumerable.Empty<T>();
        }
        private static bool _trySelectDataList<T>(ISqlExpression expression, IDataAccessor dataAccessor, [NotNullWhen(true)] out IEnumerable<T>? items)
        {
            if (expression is ISqlDataExpression dataExpression)
            {
                items = _getList<T>(dataExpression.ConfirmData(dataAccessor));
                return true;
            }
            items = default;
            return false;
        }
        private static async ValueTask<(bool result, IEnumerable<T>? items)> _trySelectDataListAsync<T>(ISqlExpression expression, IDataAccessor dataAccessor)
        {
            if (expression is ISqlDataAsyncExpression dataAsyncExpression)
            {
                var items = _getList<T>(await dataAsyncExpression.ConfirmDataAsync(dataAccessor));
                return (true, items);
            }
            else if (expression is ISqlDataExpression dataExpression)
            {
                var items = _getList<T>(dataExpression.ConfirmData(dataAccessor));
                return (true, items);
            }
            return (false, default);
        }
        private static T? _getFirstOrDefault<T>(object? value)
        {
            if (value is IEnumerable<T> items)
                return items.FirstOrDefault();
            return (T?)value;
        }
        private static bool _trySelectDataFirstOrDefault<T>(ISqlExpression expression, IDataAccessor dataAccessor, out T? item)
        {
            if (expression is ISqlDataExpression dataExpression)
            {
                item = _getFirstOrDefault<T>(dataExpression.ConfirmData(dataAccessor));
                return true;
            }
            item = default;
            return false;
        }
        private static T _getFirst<T>(object? value)
        {
            if (value == null)
                throw new ArgumentNullException(nameof(value));

            if (value is IEnumerable<T> items)
                return items.First();

            return (T)value;
        }
        private static bool _trySelectDataFirst<T>(ISqlExpression expression, IDataAccessor dataAccessor, [NotNullWhen(true)] out T? item)
        {
            if (expression is ISqlDataExpression dataExpression)
            {
                item = _getFirst<T>(dataExpression.ConfirmData(dataAccessor));
                return true;
            }
            item = default;
            return false;
        }

        private static bool _isTableSource(ISqlExpression expression)
        {
            if(expression is TableSourceExpression)
                return true;
            if (expression is ISqlExpressionProxy proxy)
                return _isTableSource(proxy.GetInner());
            return false;
        }
        private static void _buildSql(ISqlExpression expression, string providerName, ISqlBuilderContext context)
        {
            var builder = SqlBuilderFactories.Instance.Get(providerName);
            if (_isTableSource(expression))
                builder.BuildSql(expression.Select(), context);
            else
                builder.BuildSql(expression, context);
        }
        private static void _buildSql(ISqlExpression expression, IDataAccessor dataAccessor, ISqlBuilderContext context)
        {
            _buildSql(expression, dataAccessor.ProviderName, context);
        }
        private static void _buildSql(IEnumerable<ISqlExpression> expressions, string providerName, ISqlBuilderContext context)
        {
            var builder = SqlBuilderFactories.Instance.Get(providerName);
            foreach (var expression in expressions.Where(t => !t.IsNullOrEmpty()))
            {
                builder.BuildSql(expression, context);
                context.Next(";");
            }
        }
        private static void _buildSql(IEnumerable<ISqlExpression> expressions, IDataAccessor dataAccessor, ISqlBuilderContext context)
        {
            _buildSql(expressions, dataAccessor.ProviderName, context);
        }
        public static ISqlExpression IsNull(this ISqlExpression express, ISqlExpression value)
        {
            return new FuncExpression("ISNULL", express, value);
        }
        public static ISqlExpression IsNull(this ISqlExpression express, object value)
        {
            return new FuncExpression("ISNULL", express, SqlExpression.Const(value));
        }
        public static async ValueTask<DynamicObjectSet> SelectObjectAsync(this ISqlExpression expression, IDataAccessor dataAccessor, CancellationToken cancellationToken)
        {
            if (_trySelectDataDynamic(expression, dataAccessor, out DynamicObjectSet? itemsSet))
                return itemsSet;
            SqlBuilderContext context = new SqlBuilderContext();
            _buildSql(expression, dataAccessor, context);
            return await dataAccessor.SelectObjectAsync(context, cancellationToken);
        }
        public static DynamicObjectSet SelectObject(this ISqlExpression expression, IDataAccessor dataAccessor)
        {
            if (_trySelectDataDynamic(expression, dataAccessor, out DynamicObjectSet? itemsSet))
                return itemsSet;
            SqlBuilderContext context = new SqlBuilderContext();
            _buildSql(expression, dataAccessor, context);
            return dataAccessor.SelectObject(context);
        }
        private static IEnumerable<T> _doSelectData<T>(ISqlExpression expression, IDataAccessor dataAccessor)
        {
            if (_trySelectDataList(expression, dataAccessor, out IEnumerable<T>? items))
                return items;
            SqlBuilderContext context = new SqlBuilderContext();
            _buildSql(expression, dataAccessor, context);
            return dataAccessor.Select<T>(context);
        }
        private static async IAsyncEnumerable<T> _doSelectDataAsync<T>(ISqlExpression expression, IDataAccessor dataAccessor, [EnumeratorCancellation] CancellationToken cancellationToken)
        {
            var data = await _trySelectDataListAsync<T>(expression, dataAccessor);
            if (data.result && data.items != null)
            {
                foreach (var item in data.items)
                    yield return item;
            }
            else
            {
                SqlBuilderContext context = new SqlBuilderContext();
                _buildSql(expression, dataAccessor, context);
                await foreach (var item in dataAccessor.SelectAsync<T>(context, cancellationToken))
                    yield return item;
            }
        }
        //private static object _doSelectDataObjectAsync<T>(ISqlExpression expression, IDataAccessor dataAccessor, CancellationToken cancellationToken)
        //{
        //    return _doSelectDataAsync<T>(expression, dataAccessor, cancellationToken);
        //}
        private static MethodInfo _doSelectDataMethodInfo = typeof(SqlExpressionExtensions).GetMethod(nameof(_doSelectData), BindingFlags.Static | BindingFlags.NonPublic)!;
        //private static MethodInfo _doSelectDataAsyncMethodInfo = typeof(SqlExpressionExtensions).GetMethod(nameof(_doSelectDataAsync), BindingFlags.Static | BindingFlags.NonPublic)!;
        private static MethodInfo _doSelectDataAsyncMethodInfo = typeof(SqlExpressionExtensions).GetMethod(nameof(_doSelectDataAsync), BindingFlags.Static | BindingFlags.NonPublic)!;
        public static IEnumerable<T> SelectData<T>(this ISqlExpression expression, IDataAccessor dataAccessor)
        {
            return _doSelectData<T>(expression, dataAccessor);
        }
        public static object SelectData(this ISqlExpression expression, IDataAccessor dataAccessor, Type elementType)
        {
            return _doSelectDataMethodInfo.MakeGenericMethod(elementType).Invoke(null, new object[] { expression, dataAccessor })!;
        }
        public static IAsyncEnumerable<T> SelectDataAsync<T>(this ISqlExpression expression, IDataAccessor dataAccessor, CancellationToken cancellationToken = default)
        {
            return _doSelectDataAsync<T>(expression, dataAccessor, cancellationToken);
        }
        public static object SelectDataAsync(this ISqlExpression expression, IDataAccessor dataAccessor, Type elementType, CancellationToken cancellationToken = default)
        {
            return _doSelectDataAsyncMethodInfo.MakeGenericMethod(elementType).Invoke(null, new object[] { expression, dataAccessor, cancellationToken })!;
        }
        public static async ValueTask<T?> FirstOrDefaultAsync<T>(this ISqlExpression expression, IDataAccessor dataAccessor, CancellationToken cancellationToken = default)
            where T : new()
        {
            if (_trySelectDataFirstOrDefault(expression, dataAccessor, out T? item))
                return item;
            SqlBuilderContext context = new SqlBuilderContext();
            _buildSql(expression, dataAccessor, context);
            return await dataAccessor.SelectAsync<T>(context, cancellationToken).FirstOrDefaultAsync(cancellationToken);
        }
        public static T? FirstOrDefault<T>(this ISqlExpression expression, IDataAccessor dataAccessor)
            where T : new()
        {
            if (_trySelectDataFirstOrDefault(expression, dataAccessor, out T? item))
                return item;
            SqlBuilderContext context = new SqlBuilderContext();
            _buildSql(expression, dataAccessor, context);
            return dataAccessor.Select<T>(context).FirstOrDefault();
        }
        public static async ValueTask<T> FirstAsync<T>(this ISqlExpression expression, IDataAccessor dataAccessor, CancellationToken cancellationToken = default)
            where T : new()
        {
            if (_trySelectDataFirst(expression, dataAccessor, out T? item))
                return item;
            SqlBuilderContext context = new SqlBuilderContext();
            _buildSql(expression, dataAccessor, context);
            return await dataAccessor.SelectAsync<T>(context, cancellationToken).FirstAsync(cancellationToken);
        }
        public static T First<T>(this ISqlExpression expression, IDataAccessor dataAccessor)
            where T : new()
        {
            if (_trySelectDataFirst(expression, dataAccessor, out T? item))
                return item;
            SqlBuilderContext context = new SqlBuilderContext();
            _buildSql(expression, dataAccessor, context);
            return dataAccessor.Select<T>(context).First();
        }
        public static async ValueTask<int> ExecuteNonQueryAsync(this ISqlExpression expression, IDataAccessor dataAccessor, CancellationToken cancellationToken = default)
        {
            if (_trySelectDataFirstOrDefault(expression, dataAccessor, out int item))
                return item;
            SqlBuilderContext context = new SqlBuilderContext();
            _buildSql(expression, dataAccessor, context);
            return await dataAccessor.ExecuteNonQueryAsync(context, cancellationToken);
        }
        public static int ExecuteNonQuery(this ISqlExpression expression, IDataAccessor dataAccessor)
        {
            if (_trySelectDataFirstOrDefault(expression, dataAccessor, out int item))
                return item;
            SqlBuilderContext context = new SqlBuilderContext();
            _buildSql(expression, dataAccessor, context);
            return dataAccessor.ExecuteNonQuery(context);
        }
        public static async ValueTask<object?> ExecuteScalarAsync(this ISqlExpression expression, IDataAccessor dataAccessor, CancellationToken cancellationToken = default)
        {
            if (_trySelectDataFirstOrDefault(expression, dataAccessor, out object? item))
                return item;
            SqlBuilderContext context = new SqlBuilderContext();
            _buildSql(expression, dataAccessor, context);
            return await dataAccessor.ExecuteScalarAsync(context, cancellationToken);
        }
        public static object? ExecuteScalar(this ISqlExpression expression, IDataAccessor dataAccessor)
        {
            if (_trySelectDataFirstOrDefault(expression, dataAccessor, out object? item))
                return item;
            SqlBuilderContext context = new SqlBuilderContext();
            _buildSql(expression, dataAccessor, context);
            return dataAccessor.ExecuteScalar(context);
        }
        public static async ValueTask<T?> ExecuteScalarAsync<T>(this ISqlExpression expression, IDataAccessor dataAccessor, CancellationToken cancellationToken = default)
        {
            if (_trySelectDataFirstOrDefault(expression, dataAccessor, out T? item))
                return item;
            SqlBuilderContext context = new SqlBuilderContext();
            _buildSql(expression, dataAccessor, context);
            return await dataAccessor.ExecuteScalarAsync<T>(context, cancellationToken);
        }
        public static T? ExecuteScalar<T>(this ISqlExpression expression, IDataAccessor dataAccessor)
        {
            if (_trySelectDataFirstOrDefault(expression, dataAccessor, out T? item))
                return item;
            SqlBuilderContext context = new SqlBuilderContext();
            _buildSql(expression, dataAccessor, context);
            return dataAccessor.ExecuteScalar<T>(context);
        }
        public static void Build(this ISqlExpression expression, IDataAccessor dataAccessor, ISqlBuilderContext context)
        {
            _buildSql(expression, dataAccessor, context);
        }
        public static void Build(this ISqlExpression expression, string providerName, ISqlBuilderContext context)
        {
            _buildSql(expression, providerName, context);
        }
        public static void Build(this IEnumerable<ISqlExpression> expressions, IDataAccessor dataAccessor, ISqlBuilderContext context)
        {
            _buildSql(expressions, dataAccessor, context);
        }
        public static void Build(this IEnumerable<ISqlExpression> expressions, string providerName, ISqlBuilderContext context)
        {
            _buildSql(expressions, providerName, context);
        }
        public static bool IsNullOrEmpty([NotNullWhen(false)] this ISqlExpression? expresss)
        {
            return expresss == null || expresss.IsEmpty;
        }
        public static bool IsNotNullAndComplex([NotNullWhen(false)] this ISqlExpression? expresss)
        {
            return expresss != null && expresss.IsComplex;
        }
    }
}
