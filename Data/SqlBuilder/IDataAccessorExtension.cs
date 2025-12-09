using EosCore.Common.Async;
using EosCore.Common.Data.Linq;
using EosCore.Common.Data.Mapping;
using EosCore.Common.Data.SqlBuilder.Expressions;
using System;
using System.Collections.Generic;
using System.Data;
using System.Data.Common;
using System.Linq;
using System.Text;
using System.Threading;
using System.Threading.Tasks;

namespace EosCore.Common.Data.SqlBuilder
{
    using DynamicObjectSet = IEnumerable<IEnumerable<dynamic>>;
    public static class IDataAccessorExtension
    {
        private static IDataMapping _default = ObjectDataMapping.Default;
        private static IDbProviderFactory _getDbProvider(IDataAccessor dataAccessor) => dataAccessor;
        private static DynamicObjectSet _emptySelectObjectResult = new IEnumerable<dynamic>[] { Enumerable.Empty<dynamic>() };
        public static async ValueTask<object?> ExecuteScalarAsync(this IDataAccessor dataAccessor, ISqlBuilderContext context, CancellationToken cancellationToken)
        {
            object? result = default;
            var sql = context.GetSqlList(_getDbProvider(dataAccessor));
            foreach (var s in sql)
            {
                if (s != null && s.Sql != null)
                    result = await DbHelper.ExecuteScalarWithDbParametersAsync(cancellationToken, s.Sql, dataAccessor.DbConnection, dataAccessor.Transaction, CommandType.Text, false, -1, s.Parameters);
            }
            return result;
        }
        public static object? ExecuteScalar(this IDataAccessor dataAccessor, ISqlBuilderContext context)
        {
            object? result = default;
            var sql = context.GetSqlList(_getDbProvider(dataAccessor));
            foreach (var s in sql)
            {
                if (s != null && s.Sql != null)
                    result = DbHelper.ExecuteScalarWithDbParameters(s.Sql, dataAccessor.DbConnection, dataAccessor.Transaction, CommandType.Text, false, -1, s.Parameters);
            }
            return result;
        }
        public static async ValueTask<T?> ExecuteScalarAsync<T>(this IDataAccessor dataAccessor, ISqlBuilderContext context, CancellationToken cancellationToken)
        {
            T? result = default;
            var sql = context.GetSqlList(_getDbProvider(dataAccessor));
            foreach (var s in sql)
            {
                if (s != null && s.Sql != null)
                    result = await DbHelper.ExecuteScalarWithDbParametersAsync<T>(cancellationToken, s.Sql, dataAccessor.DbConnection, dataAccessor.Transaction, CommandType.Text, false, -1, s.Parameters);
            }
            return result;
        }
        public static T? ExecuteScalar<T>(this IDataAccessor dataAccessor, ISqlBuilderContext context)
        {
            T? result = default;
            var sql = context.GetSqlList(_getDbProvider(dataAccessor));
            foreach (var s in sql)
            {
                if (s != null && s.Sql != null)
                    result = DbHelper.ExecuteScalarWithDbParameters<T>(s.Sql, dataAccessor.DbConnection, dataAccessor.Transaction, CommandType.Text, false, -1, s.Parameters);
            }
            return result;
        }
        public static int ExecuteNonQuery(this IDataAccessor dataAccessor, ISqlBuilderContext context)
        {
            int result = default;
            var sql = context.GetSqlList(_getDbProvider(dataAccessor));
            foreach (var s in sql)
            {
                if (s != null && s.Sql != null)
                    result = DbHelper.ExecuteNonQueryWithDbParameters(s.Sql, dataAccessor.DbConnection, dataAccessor.Transaction, CommandType.Text, false, -1, s.Parameters);
            }
            return result;
        }
        public static async ValueTask<int> ExecuteNonQueryAsync(this IDataAccessor dataAccessor, ISqlBuilderContext context, CancellationToken cancellationToken)
        {
            int result = default;
            var sql = context.GetSqlList(_getDbProvider(dataAccessor));
            foreach (var s in sql)
            {
                if (s != null && s.Sql != null)
                    result = await DbHelper.ExecuteNonQueryWithDbParametersAsync(cancellationToken, s.Sql, dataAccessor.DbConnection, dataAccessor.Transaction, CommandType.Text, false, -1, s.Parameters);
            }
            return result;
        }
        private static DynamicObjectSet _emptyResultSet = new[] { Enumerable.Empty<dynamic>() };
        public static async ValueTask<DynamicObjectSet> SelectObjectAsync(this IDataAccessor dataAccessor, ISqlBuilderContext context, CancellationToken cancellationToken)
        {
            DynamicObjectSet result = _emptyResultSet;
            var sql = context.GetSqlList(_getDbProvider(dataAccessor));
            foreach (var s in sql)
            {
                if (s != null && s.Sql != null)
                    result = (await DbHelper.SelectObjectWithDbParametersAsync(cancellationToken, s.Sql, dataAccessor.DbConnection, dataAccessor.Transaction, CommandType.Text, false, -1, s.Parameters));
            }
            return result;
        }
        public static DynamicObjectSet SelectObject(this IDataAccessor dataAccessor, ISqlBuilderContext context)
        {
            DynamicObjectSet result = _emptyResultSet;
            var sql = context.GetSqlList(_getDbProvider(dataAccessor));
            foreach (var s in sql)
            {
                if (s != null && s.Sql != null)
                    result = DbHelper.SelectObjectWithDbParameters(s.Sql, dataAccessor.DbConnection, dataAccessor.Transaction, CommandType.Text, false, -1, s.Parameters);
            }
            return result;
        }
        public static IAsyncEnumerable<T> SelectAsync<T>(this IDataAccessor dataAccessor, ISqlBuilderContext context, CancellationToken cancellationToken)
        {
            IAsyncEnumerable<T> result = AsyncEnumerable.Empty<T>();
            var sql = context.GetSqlList(_getDbProvider(dataAccessor));
            foreach (var s in sql)
            {
                if (s != null && s.Sql != null)
                   result = DbHelper.SelectEnumerableWithDbParametersAsync<T>(cancellationToken, s.Sql, dataAccessor.DbConnection, dataAccessor.Transaction, CommandType.Text, false, -1, s.Parameters);
            }
            return result;
        }
        public static IEnumerable<T> Select<T>(this IDataAccessor dataAccessor, ISqlBuilderContext context)
        {
            IEnumerable<T> result = Enumerable.Empty<T>();
            var sql = context.GetSqlList(_getDbProvider(dataAccessor));
            foreach (var s in sql)
            {
                if (s != null && s.Sql != null)
                    result = DbHelper.SelectWithDbParameters<T>(s.Sql, dataAccessor.DbConnection, dataAccessor.Transaction, CommandType.Text, false, -1, s.Parameters);
            }
            return result;
        }
        public static string? GetSql(this IDataAccessor dataAccessor, IDataMapping dataMapping, IQueryable query)
        {
            var provider = new QueryProvider(dataAccessor, dataMapping);
            var sql = provider.BuildSql(query.Expression);
            var sqlContext = new SqlBuilderContext();
            sql.Build(dataAccessor, sqlContext);
            return sqlContext.GetSql();
        }
        public static string? GetSql(this IDataAccessor dataAccessor, IQueryable query)
        {
            if (query.TryBuild(out var expression))
            {
                var sqlContext = new SqlBuilderContext();
                expression.Build(dataAccessor, sqlContext);
                return sqlContext.GetSql();
            }
            return GetSql(dataAccessor, _default, query);
        }
    }
}
