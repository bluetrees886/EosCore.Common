using System;
using System.Collections.Generic;
using System.Data;
using System.Data.Common;
using System.Linq;
using System.Text;
using System.Threading;
using System.Threading.Tasks;

namespace EosCore.Common.Data
{
    public static partial class DbHelper
    {
        private static object? _doExecuteScalar(ProparedSql paraSql, IDbConnection conn, IDbTransaction? trans, CommandType type, bool recompile, int timeOut)
        {
            using (IDbCommand comm = conn.CreateCommand())
            {
                comm.Connection = conn;
                comm.CommandText = recompile ? _propareRecompileSql(paraSql.Sql, type) : paraSql.Sql;
                comm.Transaction = LimitTrans(trans);
                comm.CommandType = type;
                comm.CommandTimeout = timeOut >= 0 ? timeOut : comm.CommandTimeout;
                foreach (var p in _createParameters(comm, paraSql.Paras))
                    comm.Parameters.Add(p);
                return _sqlExecuteWrape(() => comm.ExecuteScalar(), conn, comm.CommandText);
            }
        }
        private static object? _doExecuteScalarWithDbParameter(string sql, IDbConnection conn, IDbTransaction? trans, CommandType type, bool recompile, int timeOut, IDbDataParameter?[] ps)
        {
            using (IDbCommand comm = conn.CreateCommand())
            {
                comm.Connection = conn;
                comm.CommandText = recompile ? _propareRecompileSql(sql, type) : sql;
                comm.Transaction = LimitTrans(trans);
                comm.CommandType = type;
                comm.CommandTimeout = timeOut >= 0 ? timeOut : comm.CommandTimeout;
                if (ps != null)
                    foreach (var p in ps)
                        comm.Parameters.Add(p);
                return _sqlExecuteWrape(() => comm.ExecuteScalar(), conn, comm.CommandText);
            }
        }
        private static async ValueTask<object?> _doExecuteScalarAsync(ProparedSql paraSql, DbConnection conn, DbTransaction? trans, CommandType type, bool recompile, int timeOut, CancellationToken cancellationToken)
        {
            using (DbCommand comm = conn.CreateCommand())
            {
                comm.Connection = conn;
                comm.CommandText = recompile ? _propareRecompileSql(paraSql.Sql, type) : paraSql.Sql;
                comm.Transaction = LimitTrans(trans);
                comm.CommandType = type;
                comm.CommandTimeout = timeOut >= 0 ? timeOut : comm.CommandTimeout;
                foreach (var p in _createParameters(comm, paraSql.Paras))
                    comm.Parameters.Add(p);
                return await _sqlExecuteWrapeAsync(async (token) => await comm.ExecuteScalarAsync(token), conn, comm.CommandText, cancellationToken);
            }
        }
        private static async ValueTask<object?> _doExecuteScalarWithDbParameterAsync(string sql, DbConnection conn, DbTransaction? trans, CommandType type, bool recompile, int timeOut, IDbDataParameter?[] ps, CancellationToken cancellationToken)
        {
            using (DbCommand comm = conn.CreateCommand())
            {
                comm.Connection = conn;
                comm.CommandText = recompile ? _propareRecompileSql(sql, type) : sql;
                comm.Transaction = LimitTrans(trans);
                comm.CommandType = type;
                comm.CommandTimeout = timeOut >= 0 ? timeOut : comm.CommandTimeout;
                if (ps != null)
                    comm.Parameters.AddRange(ps);
                return await _sqlExecuteWrapeAsync(async (token) => await comm.ExecuteScalarAsync(token), conn, comm.CommandText, cancellationToken);
            }
        }
        private static int _doExecuteNonQuery(ProparedSql paraSql, IDbConnection conn, IDbTransaction? trans, CommandType type, bool recompile, int timeOut)
        {
            using (IDbCommand comm = conn.CreateCommand())
            {
                comm.Connection = conn;
                comm.CommandText = recompile ? _propareRecompileSql(paraSql.Sql, type) : paraSql.Sql;
                comm.Transaction = LimitTrans(trans);
                comm.CommandType = type;
                comm.CommandTimeout = timeOut >= 0 ? timeOut : comm.CommandTimeout;
                foreach (var p in _createParameters(comm, paraSql.Paras))
                    comm.Parameters.Add(p);
                return _sqlExecuteWrape(() => comm.ExecuteNonQuery(), conn, comm.CommandText);
            }
        }
        private static int _doExecuteNonQueryWithDbParameters(string sql, IDbConnection conn, IDbTransaction? trans, CommandType type, bool recompile, int timeOut, IDbDataParameter?[] ps)
        {
            using (IDbCommand comm = conn.CreateCommand())
            {
                comm.Connection = conn;
                comm.CommandText = recompile ? _propareRecompileSql(sql, type) : sql;
                comm.Transaction = LimitTrans(trans);
                comm.CommandType = type;
                comm.CommandTimeout = timeOut >= 0 ? timeOut : comm.CommandTimeout;
                if (ps != null)
                    foreach (var p in ps)
                        comm.Parameters.Add(p);
                return _sqlExecuteWrape(() => comm.ExecuteNonQuery(), conn, comm.CommandText);
            }
        }
        private static async ValueTask<int> _doExecuteNonQueryAsync(ProparedSql paraSql, DbConnection conn, DbTransaction? trans, CommandType type, bool recompile, int timeOut, CancellationToken cancellationToken)
        {
            using (DbCommand comm = conn.CreateCommand())
            {
                comm.Connection = conn;
                comm.CommandText = recompile ? _propareRecompileSql(paraSql.Sql, type) : paraSql.Sql;
                comm.Transaction = LimitTrans(trans);
                comm.CommandType = type;
                comm.CommandTimeout = timeOut >= 0 ? timeOut : comm.CommandTimeout;
                foreach (var p in _createParameters(comm, paraSql.Paras))
                    comm.Parameters.Add(p);
                return await _sqlExecuteWrapeAsync(async (token) => await comm.ExecuteNonQueryAsync(token), conn, comm.CommandText, cancellationToken);
            }
        }
        private static async ValueTask<int> _doExecuteNonQueryWithDbParametersAsync(string sql, DbConnection conn, DbTransaction? trans, CommandType type, bool recompile, int timeOut, IDbDataParameter?[] ps, CancellationToken cancellationToken)
        {
            using (DbCommand comm = conn.CreateCommand())
            {
                comm.Connection = conn;
                comm.CommandText = recompile ? _propareRecompileSql(sql, type) : sql;
                comm.Transaction = LimitTrans(trans);
                comm.CommandType = type;
                comm.CommandTimeout = timeOut >= 0 ? timeOut : comm.CommandTimeout;
                if (ps != null)
                    comm.Parameters.AddRange(ps);
                return await _sqlExecuteWrapeAsync(async (token) => await comm.ExecuteNonQueryAsync(token), conn, comm.CommandText, cancellationToken);
            }
        }

        public static object? ExecuteScalar(string sql, IDbConnection conn, IDbTransaction? trans, CommandType type = CommandType.Text, bool recompile = true, int timeOut = DefaultTimeOut, params object?[] ps)
        {
            conn = LimitConn(conn);
            var paraSql = _propareSql(sql, ps);
            return GetNetValue(_doExecuteScalar(paraSql, conn, trans, type, recompile, timeOut));
        }
        public static async ValueTask<object?> ExecuteScalarAsync(string sql, IDbConnection conn, IDbTransaction? trans, CommandType type = CommandType.Text, bool recompile = true, int timeOut = DefaultTimeOut, params object?[] ps)
        {
            return await ExecuteScalarAsync(CancellationToken.None, sql, conn, trans, type, recompile, timeOut, ps);
        }
        public static async ValueTask<object?> ExecuteScalarAsync(CancellationToken cancellationToken, string sql, IDbConnection conn, IDbTransaction? trans, CommandType type = CommandType.Text, bool recompile = true, int timeOut = DefaultTimeOut, params object?[] ps)
        {
            if (conn is DbConnection dbconn)
            {
                dbconn = LimitConn(dbconn);
                var paraSql = _propareSql(sql, ps);
                return await _doExecuteScalarAsync(paraSql, dbconn, (DbTransaction?)trans, type, recompile, timeOut, cancellationToken);
            }
            else
            {
                return ExecuteScalar(sql, conn, trans, type, recompile, timeOut, ps);
            }
        }
        public static object? ExecuteScalarFormat(FormattableString sql, IDbConnection conn, IDbTransaction? trans, CommandType type = CommandType.Text, bool recompile = true, int timeOut = DefaultTimeOut)
        {
            conn = LimitConn(conn);
            var paraSql = _propareSql(sql);
            return GetNetValue(_doExecuteScalar(paraSql, conn, trans, type, recompile, timeOut));
        }
        public static async ValueTask<object?> ExecuteScalarFormatAsync(FormattableString sql, IDbConnection conn, IDbTransaction? trans, CommandType type = CommandType.Text, bool recompile = true, int timeOut = DefaultTimeOut)
        {
            return await ExecuteScalarFormatAsync(CancellationToken.None, sql, conn, trans, type, recompile, timeOut);
        }
        public static async ValueTask<object?> ExecuteScalarFormatAsync(CancellationToken cancellationToken, FormattableString sql, IDbConnection conn, IDbTransaction? trans, CommandType type = CommandType.Text, bool recompile = true, int timeOut = DefaultTimeOut)
        {
            if (conn is DbConnection dbconn)
            {
                dbconn = LimitConn(dbconn);
                var paraSql = _propareSql(sql);
                return await _doExecuteScalarAsync(paraSql, dbconn, (DbTransaction?)trans, type, recompile, timeOut, cancellationToken);
            }
            else
            {
                return ExecuteScalarFormat(sql, conn, trans, type, recompile, timeOut);
            }
        }
        public static object? ExecuteScalarWithDbParameters(string sql, IDbConnection conn, IDbTransaction? trans, CommandType type = CommandType.Text, bool recompile = true, int timeOut = DefaultTimeOut, params IDbDataParameter?[] ps)
        {
            conn = LimitConn(conn);
            return GetNetValue(_doExecuteScalarWithDbParameter(sql, conn, trans, type, recompile, timeOut, ps));
        }
        public static async ValueTask<object?> ExecuteScalarWithDbParametersAsync(string sql, IDbConnection conn, IDbTransaction? trans, CommandType type = CommandType.Text, bool recompile = true, int timeOut = DefaultTimeOut, params IDbDataParameter?[] ps)
        {
            return await ExecuteScalarWithDbParametersAsync(CancellationToken.None, sql, conn, trans, type, recompile, timeOut, ps);
        }
        public static async ValueTask<object?> ExecuteScalarWithDbParametersAsync(CancellationToken cancellationToken, string sql, IDbConnection conn, IDbTransaction? trans, CommandType type = CommandType.Text, bool recompile = true, int timeOut = DefaultTimeOut, params IDbDataParameter?[] ps)
        {
            if (conn is DbConnection dbconn)
            {
                dbconn = LimitConn(dbconn);
                return GetNetValue(await _doExecuteScalarWithDbParameterAsync(sql, dbconn, (DbTransaction?)trans, type, recompile, timeOut, ps, cancellationToken));  
            }
            else
            {
                return ExecuteScalarWithDbParameters(sql, conn, trans, type, recompile, timeOut, ps);
            }
        }

        public static T? ExecuteScalar<T>(string sql, IDbConnection conn, IDbTransaction? trans, CommandType type = CommandType.Text, bool recompile = true, int timeOut = DefaultTimeOut, params object?[] ps)
        {
            conn = LimitConn(conn);
            var paraSql = _propareSql(sql, ps);
            return GetNetValue<T>(_doExecuteScalar(paraSql, conn, trans, type, recompile, timeOut));
        }
        public static async ValueTask<T?> ExecuteScalarAsync<T>(string sql, IDbConnection conn, IDbTransaction? trans, CommandType type = CommandType.Text, bool recompile = true, int timeOut = DefaultTimeOut, params object?[] ps)
        {
            return await ExecuteScalarAsync<T>(CancellationToken.None, sql, conn, trans, type, recompile, timeOut, ps);
        }
        public static async ValueTask<T?> ExecuteScalarAsync<T>(CancellationToken cancellationToken, string sql, IDbConnection conn, IDbTransaction? trans, CommandType type = CommandType.Text, bool recompile = true, int timeOut = DefaultTimeOut, params object?[] ps)
        {
            if (conn is DbConnection dbconn)
            {
                dbconn = LimitConn(dbconn);
                var paraSql = _propareSql(sql, ps);
                return GetNetValue<T>(await _doExecuteScalarAsync(paraSql, dbconn, (DbTransaction?)trans, type, recompile, timeOut, cancellationToken));
            }
            else
            {
                return ExecuteScalar<T>(sql, conn, trans, type, recompile, timeOut, ps);
            }
        }
        public static T? ExecuteScalarFormat<T>(FormattableString sql, IDbConnection conn, IDbTransaction? trans, CommandType type = CommandType.Text, bool recompile = true, int timeOut = DefaultTimeOut)
        {
            conn = LimitConn(conn);
            var paraSql = _propareSql(sql);
            return GetNetValue<T>(_doExecuteScalar(paraSql, conn, trans, type, recompile, timeOut));
        }
        public static async ValueTask<T?> ExecuteScalarFormatAsync<T>(FormattableString sql, IDbConnection conn, IDbTransaction? trans, CommandType type = CommandType.Text, bool recompile = true, int timeOut = DefaultTimeOut)
        {
            return await ExecuteScalarFormatAsync<T>(CancellationToken.None, sql, conn, trans, type, recompile, timeOut);
        }
        public static async ValueTask<T?> ExecuteScalarFormatAsync<T>(CancellationToken cancellationToken, FormattableString sql, IDbConnection conn, IDbTransaction? trans, CommandType type = CommandType.Text, bool recompile = true, int timeOut = DefaultTimeOut)
        {
            if (conn is DbConnection dbconn)
            {
                dbconn = LimitConn(dbconn);
                var paraSql = _propareSql(sql);
                return GetNetValue<T>(await _doExecuteScalarAsync(paraSql, dbconn, (DbTransaction?)trans, type, recompile, timeOut, cancellationToken));
            }
            else
            {
                return ExecuteScalarFormat<T>(sql, conn, trans, type, recompile, timeOut);
            }
        }
        public static T? ExecuteScalarWithDbParameters<T>(string sql, IDbConnection conn, IDbTransaction? trans, CommandType type = CommandType.Text, bool recompile = true, int timeOut = DefaultTimeOut, params IDbDataParameter?[] ps)
        {
            conn = LimitConn(conn);
            return GetNetValue<T>(_doExecuteScalarWithDbParameter(sql, conn, trans, type, recompile, timeOut, ps));
        }
        public static async ValueTask<T?> ExecuteScalarWithDbParametersAsync<T>(string sql, IDbConnection conn, IDbTransaction? trans, CommandType type = CommandType.Text, bool recompile = true, int timeOut = DefaultTimeOut, params IDbDataParameter?[] ps)
        {
            return await ExecuteScalarWithDbParametersAsync<T>(CancellationToken.None, sql, conn, trans, type, recompile, timeOut, ps);
        }
        public static async ValueTask<T?> ExecuteScalarWithDbParametersAsync<T>(CancellationToken cancellationToken, string sql, IDbConnection conn, IDbTransaction? trans, CommandType type = CommandType.Text, bool recompile = true, int timeOut = DefaultTimeOut, params IDbDataParameter?[] ps)
        {
            if (conn is DbConnection dbconn)
            {
                dbconn = LimitConn(dbconn);
                return GetNetValue<T>(await _doExecuteScalarWithDbParameterAsync(sql, dbconn, (DbTransaction?)trans, type, recompile, timeOut, ps, cancellationToken));
            }
            else
            {
                return ExecuteScalarWithDbParameters<T>(sql, conn, trans, type, recompile, timeOut, ps);
            }
        }

        public static int ExecuteNonQuery(string sql, IDbConnection conn, IDbTransaction? trans, CommandType type = CommandType.Text, bool recompile = true, int timeOut = DefaultTimeOut, params object?[] ps)
        {
            conn = LimitConn(conn);
            var paraSql = _propareSql(sql, ps);
            return _doExecuteNonQuery(paraSql, conn, trans, type, recompile, timeOut);
        }
        public static async ValueTask<int> ExecuteNonQueryAsync(string sql, IDbConnection conn, IDbTransaction? trans, CommandType type = CommandType.Text, bool recompile = true, int timeOut = DefaultTimeOut, params object?[] ps)
        {
            return await ExecuteNonQueryAsync(CancellationToken.None, sql, conn, trans, type, recompile, timeOut, ps);
        }
        public static async ValueTask<int> ExecuteNonQueryAsync(CancellationToken cancellationToken, string sql, IDbConnection conn, IDbTransaction? trans, CommandType type = CommandType.Text, bool recompile = true, int timeOut = DefaultTimeOut, params object?[] ps)
        {
            if (conn is DbConnection dbconn)
            {
                dbconn = LimitConn(dbconn);
                var paraSql = _propareSql(sql, ps);
                return await _doExecuteNonQueryAsync(paraSql, dbconn, (DbTransaction?)trans, type, recompile, timeOut, cancellationToken);
            }
            else
            {
                return ExecuteNonQuery(sql, conn, trans, type, recompile, timeOut, ps);
            }
        }
        public static int ExecuteNonQueryFormat(FormattableString sql, IDbConnection conn, IDbTransaction? trans, CommandType type = CommandType.Text, bool recompile = true, int timeOut = DefaultTimeOut)
        {
            conn = LimitConn(conn);
            var paraSql = _propareSql(sql);
            return _doExecuteNonQuery(paraSql, conn, trans, type, recompile, timeOut);
        }
        public static async ValueTask<int> ExecuteNonQueryFormatAsync(FormattableString sql, IDbConnection conn, IDbTransaction? trans, CommandType type = CommandType.Text, bool recompile = true, int timeOut = DefaultTimeOut)
        {
            return await ExecuteNonQueryFormatAsync(CancellationToken.None, sql, conn, trans, type, recompile, timeOut);
        }
        public static async ValueTask<int> ExecuteNonQueryFormatAsync(CancellationToken cancellationToken, FormattableString sql, IDbConnection conn, IDbTransaction? trans, CommandType type = CommandType.Text, bool recompile = true, int timeOut = DefaultTimeOut)
        {
            if (conn is DbConnection dbconn)
            {
                dbconn = LimitConn(dbconn);
                var paraSql = _propareSql(sql);
                return await _doExecuteNonQueryAsync(paraSql, dbconn, (DbTransaction?)trans, type, recompile, timeOut, cancellationToken);
            }
            else
            {
                return ExecuteNonQueryFormat(sql, conn, trans, type, recompile, timeOut);
            }
        }
        public static int ExecuteNonQueryWithDbParameters(string sql, IDbConnection conn, IDbTransaction? trans, CommandType type = CommandType.Text, bool recompile = true, int timeOut = DefaultTimeOut, params IDbDataParameter?[] ps)
        {
            conn = LimitConn(conn);
            return _doExecuteNonQueryWithDbParameters(sql, conn, trans, type, recompile, timeOut, ps);
        }
        public static async ValueTask<int> ExecuteNonQueryWithDbParametersAsync(string sql, IDbConnection conn, IDbTransaction? trans, CommandType type = CommandType.Text, bool recompile = true, int timeOut = DefaultTimeOut, params IDbDataParameter?[] ps)
        {
            return await ExecuteNonQueryWithDbParametersAsync(CancellationToken.None, sql, conn, trans, type, recompile, timeOut, ps);
        }
        public static async ValueTask<int> ExecuteNonQueryWithDbParametersAsync(CancellationToken cancellationToken, string sql, IDbConnection conn, IDbTransaction? trans, CommandType type = CommandType.Text, bool recompile = true, int timeOut = DefaultTimeOut, params IDbDataParameter?[] ps)
        {
            if (conn is DbConnection dbconn)
            {
                dbconn = LimitConn(dbconn);
                return await _doExecuteNonQueryWithDbParametersAsync(sql, dbconn, (DbTransaction?)trans, type, recompile, timeOut, ps, cancellationToken);
            }
            else
            {
                return ExecuteNonQueryWithDbParameters(sql, conn, trans, type, recompile, timeOut, ps);
            }
        }
    }
}
