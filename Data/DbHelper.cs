using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Data;
using System.Data.Common;
using System.Dynamic;
using System.Reflection;
using System.Collections;
using System.Runtime.CompilerServices;
using EosCore.Common.Async;
using EosCore.Common.Dynamic;
using System.Threading;
using System.Diagnostics;
using System.Diagnostics.CodeAnalysis;
using System.ComponentModel;

namespace EosCore.Common.Data
{
    public static partial class DbHelper
    {
        struct ProparedSql
        {
            public string Sql;
            public KeyValuePair<string, object?>[]? Paras;
            public ProparedSql(string sql, KeyValuePair<string, object?>[]? paras)
            {
                Sql = sql;
                Paras = paras;
            }
        }
        private static bool _tryGetDbDataSource(IDbConnection conn, out string dataSource)
        {
            if (DataEnvironment.TryGetDbProviderFactory(conn, out IDbProviderFactory? dbProviderFactory) && dbProviderFactory != null)
            {
                dataSource = dbProviderFactory.GetDataSource(conn);
                return true;
            }
            if (conn is DbConnection dbconn)
            {
                dataSource = dbconn.DataSource;
                return true;
            }
            dataSource = string.Empty;
            return false;
        }
        private static T _sqlExecuteWrape<T>(Func<T> func, IDbConnection conn, string sql)
        {
            try
            {
                if (conn.State == ConnectionState.Closed)
                    conn.Open();
                return func();
            }
            catch (Exception e)
            {
                throw new Exception(string.Format("{0},{1}", string.Format(Resource.SqlHelperExecuteCommandErrorText, sql), e.Message), e);
            }
        }
        private static async ValueTask<T> _sqlExecuteWrapeAsync<T>(Func<CancellationToken, ValueTask<T>> func, DbConnection conn, string sql, CancellationToken cancellationToken)
        {
            try
            {
                if (conn.State == ConnectionState.Closed)
                    await conn.OpenAsync(cancellationToken);
                return await func(cancellationToken);
            }
            catch (Exception e)
            {
                throw new Exception(string.Format("{0},{1}", string.Format(Resource.SqlHelperExecuteCommandErrorText, sql), e.Message), e);
            }
        }
        private static string _propareRecompileSql(string sql, CommandType type)
        {
            switch (type)
            {
                case CommandType.Text:
                    return string.Format("{0} OPTION(RECOMPILE)", sql.TrimEnd(' ', ';'));
                default:
                    return sql;
            }
        }
        private static IEnumerable<Type> _getGenericIEnumerables(object o)
        {
            return o.GetType()
                    .GetInterfaces()
                    .Where(t => t.IsGenericType
                        && t.GetGenericTypeDefinition() == typeof(IEnumerable<>))
                    .Select(t => t.GetGenericArguments()[0]);
        }
        private static void _propareConstParameters(object? p, List<KeyValuePair<string, object?>> list, List<string> paraNames, ref int idx, string paraPrefix)
        {
            var name = $"@para{paraPrefix}{idx++}";
            list.Add(new KeyValuePair<string, object?>(name, p));
            paraNames.Add(name);
        }
        private static IEnumerable<int> _getArrayIndex(Array array)
        {
            for (int i = 0; i < array.Length; i++)
                yield return i;
        }
        private static object?[] _toArray(IEnumerable list)
        {
            var ret = new List<object?>();
            foreach (var item in list)
                ret.Add(item);
            return ret.ToArray();
        }
        private static object?[] _toObjectArray(Array list)
        {
            var ret = new object[list.Length];
            list.CopyTo(ret, 0);
            return ret;
        }
        private static void _propareArrayParameters(Array ops, List<KeyValuePair<string, object?>> list, List<string> paraNames, ref int idx, string paraPrefix)
        {
            if (ops.Length > 0)
            {
                var sqlPara = _propareSql($"({string.Join(",", _getArrayIndex(ops).Select(idx => $"{{{idx}}}"))})", _toObjectArray(ops), $"{paraPrefix}{idx++}_");
                if (sqlPara.Paras != null)
                    list.AddRange(sqlPara.Paras);
                paraNames.Add(sqlPara.Sql);
            }
        }
        private static void _propareEnumerableParameters(IEnumerable ops, List<KeyValuePair<string, object?>> list, List<string> paraNames, ref int idx, string paraPrefix)
        {
            object?[] array = _toArray(ops);
            _propareArrayParameters(array, list, paraNames, ref idx, paraPrefix);
        }
        private static (KeyValuePair<string, object?>[]? list, string[]? names) _propareSqlParameters(object?[]? ps, string paraPrefix = "")
        {
            if (ps != null)
            {
                int idx = 0;
                List<KeyValuePair<string, object?>> list = new List<KeyValuePair<string, object?>>(ps.Length);
                List<string> paraNames = new List<string>(ps.Length);
                foreach (var p in ps)
                {
                    if (p is KeyValuePair<string, object?> ip)
                    {
                        list.Add(ip);
                    }
                    else if (p is IEnumerable<KeyValuePair<string, object?>> ips)
                    {
                        list.AddRange(ips);
                    }
                    else if (p is string)
                    {
                        _propareConstParameters(p, list, paraNames, ref idx, paraPrefix);
                    }
                    else if (p is Array array)
                    {
                        _propareArrayParameters(array, list, paraNames, ref idx, paraPrefix);
                    }
                    else if (p is IEnumerable ops/* && !_getGenericIEnumerables(p).Any(t => t != typeof(object))*/)
                    {
                        _propareEnumerableParameters(ops, list, paraNames, ref idx, paraPrefix);
                    }
                    else
                    {
                        _propareConstParameters(p, list, paraNames, ref idx, paraPrefix);
                    }
                }
                return (list.ToArray(), paraNames.ToArray());
            }
            return default;
        }
        private static ProparedSql _propareSql(string sql, object?[] ps, string paraPrefix = "")
        {
            var para = _propareSqlParameters(ps, paraPrefix);
            if (para.names != null)
                sql = string.Format(sql, para.names);
            return new(sql, para.list);
        }
        private static ProparedSql _propareSql(string sql, IDbDataParameter?[] ps, string paraPrefix = "")
        {
            var para = _propareSqlParameters(ps, paraPrefix);
            if (para.names != null)
                sql = string.Format(sql, para.names);
            return new(sql, para.list);
        }
        private static ProparedSql _propareSql(FormattableString sql, string paraPrefix = "")
        {
            return _propareSql(sql.Format, sql.GetArguments(), paraPrefix);
            //string text = string.Empty;
            //var para = _propareSqlParameters(sql.GetArguments(), paraPrefix);
            //if (para.names != null)
            //    text = string.Format(sql.Format, para.names);
            //return new(text, para.list);
        }
        private static IEnumerable<IDbDataParameter> _createParameters(IDbCommand comm, IEnumerable<KeyValuePair<string, object?>>? ps)
        {
            if (ps != null)
            {
                foreach (var p in ps)
                {
                    IDbDataParameter para = comm.CreateParameter();
                    para.ParameterName = p.Key;
                    para.Value = GetDbValue(p.Value);
                    yield return para;
                }
            }
        }
        private static IEnumerable<DbParameter> _createParameters(DbCommand comm, IEnumerable<KeyValuePair<string, object?>>? ps)
        {
            if (ps != null)
            {
                foreach (var p in ps)
                {
                    DbParameter para = comm.CreateParameter();
                    para.ParameterName = p.Key;
                    para.Value = GetDbValue(p.Value);
                    yield return para;
                }
            }
        }

        public static DbClientFactory GetClientFactory(string? providerName)
        {
            if (string.IsNullOrEmpty(providerName))
                providerName = DefaultProviderName;
            return new DbClientFactory(providerName, DbProviderFactories.GetFactory(providerName), null, null);
        }
        public static DbConnection GenarateConn(string connstr, string providerInvariantName = DefaultProviderName)
        {
            var conn = DbProviderFactories.GetFactory(providerInvariantName).CreateConnection();
            if (conn == null)
                throw new Exception(string.Format(Resource.GenarateConnectionFailt, providerInvariantName));
            conn.ConnectionString = connstr;
            return conn;
        }
        public const int DefaultTimeOut = -1;

        /// <summary>
        /// 检查数据库链接是否受限，不受限则返回实际的数据库链接
        /// </summary>
        /// <typeparam name="T">需要检查的链接</typeparam>
        /// <param name="conn">返回实际的数据库链接</param>
        /// <returns></returns>
        public static T LimitConn<T>(T conn)
            where T : IDbConnection
        {
            string dataSource;
            if (_tryGetDbDataSource(conn, out dataSource))
                LimitServicesManager.DecideDBsLimit(dataSource);
            if (DataEnvironment.TryGetStoreConnection(conn, out T? storeConn) && storeConn != null)
                conn = storeConn;
            return conn;
        }
        public static T? LimitTrans<T>(T? trans)
            where T : IDbTransaction
        {
            if (trans != null && DataEnvironment.TryGetStoreTransaction(trans, out T? storeTrans))
                trans = storeTrans;
            return trans;
        }

        public static object? GetNetValue(object? value)
        {
            if (value == null || System.Convert.IsDBNull(value))
                return default;
            return value;
        }
        public static T? GetNetValue<T>(object? value)
        {
            if (value == null || System.Convert.IsDBNull(value))
                return default;
            return Convert<T>(value);
            //return (T)value;
        }
        public static object GetDbValue(object? value)
        {
            if (value == null)
                return DBNull.Value;
            return value;
        }
        public static T? GetValue<T>(this IDataReader reader, string name, T? defaultValue = default)
        {
            return Convert(GetNetValue(reader[name]), defaultValue);
        }
    }
}
