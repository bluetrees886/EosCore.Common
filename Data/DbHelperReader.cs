using System;
using System.Collections.Generic;
using System.Data.Common;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading;
using System.Threading.Tasks;

namespace EosCore.Common.Data
{
    public static partial class DbHelper
    {
        private static IDataReader _doSelectReader(ProparedSql paraSql, IDbConnection conn, IDbTransaction? trans, CommandType type, bool recompile, int timeOut)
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
                return _sqlExecuteWrape(() => comm.ExecuteReader(), conn, comm.CommandText);
            }
        }
        private static async ValueTask<IDataReader> _doSelectReaderAsync(ProparedSql paraSql, DbConnection dbconn, DbTransaction? trans, CommandType type, bool recompile, int timeOut, CancellationToken cancellationToken)
        {
            using (var comm = dbconn.CreateCommand())
            {
                comm.Connection = dbconn;
                comm.CommandText = recompile ? _propareRecompileSql(paraSql.Sql, type) : paraSql.Sql;
                comm.Transaction = LimitTrans(trans);
                comm.CommandType = type;
                comm.CommandTimeout = timeOut >= 0 ? timeOut : comm.CommandTimeout;
                foreach (var para in _createParameters(comm, paraSql.Paras))
                    comm.Parameters.Add(para);
                return await _sqlExecuteWrapeAsync(async (token) => await comm.ExecuteReaderAsync(token), dbconn, comm.CommandText, cancellationToken);
            }
        }
        private static IDataReader _doSelectReaderWithDbParameters(string sql, IDbConnection conn, IDbTransaction? trans, CommandType type, bool recompile, int timeOut, IDbDataParameter[] ps)
        {
            using (IDbCommand comm = conn.CreateCommand())
            {
                comm.Connection = conn;
                comm.CommandText = recompile ? _propareRecompileSql(sql, type) : sql;
                comm.Transaction = LimitTrans(trans);
                comm.CommandType = type;
                comm.CommandTimeout = timeOut >= 0 ? timeOut : comm.CommandTimeout;
                if (ps != null)
                {
                    foreach (var p in ps)
                    {
                        comm.Parameters.Add(p);
                    }
                }
                return _sqlExecuteWrape(() => comm.ExecuteReader(), conn, comm.CommandText);
            }
        }
        private static async ValueTask<IDataReader> _doSelectReaderWithDbParametersAsync(string sql, DbConnection dbconn, DbTransaction? trans, CommandType type, bool recompile, int timeOut, IDbDataParameter[] ps, CancellationToken cancellationToken)
        {
            using (var comm = dbconn.CreateCommand())
            {
                comm.Connection = dbconn;
                comm.CommandText = recompile ? _propareRecompileSql(sql, type) : sql;
                comm.Transaction = LimitTrans(trans);
                comm.CommandType = type;
                comm.CommandTimeout = timeOut >= 0 ? timeOut : comm.CommandTimeout;
                if (ps != null)
                    comm.Parameters.AddRange(ps);
                return await _sqlExecuteWrapeAsync(async (token) => await comm.ExecuteReaderAsync(token), dbconn, comm.CommandText, cancellationToken);
            }
        }
        public static async ValueTask<IDataReader> SelectReaderAsync(string sql, IDbConnection conn, IDbTransaction? trans, CommandType type = CommandType.Text, bool recompile = true, int timeOut = DefaultTimeOut, params object?[] ps)
        {
            return await SelectReaderAsync(CancellationToken.None, sql, conn, trans, type, recompile, timeOut, ps);
        }
        public static async ValueTask<IDataReader> SelectReaderAsync(CancellationToken cancellationToken, string sql, IDbConnection conn, IDbTransaction? trans, CommandType type = CommandType.Text, bool recompile = true, int timeOut = DefaultTimeOut, params object?[] ps)
        {
            if (conn is DbConnection dbconn)
            {
                dbconn = LimitConn(dbconn);
                var paraSql = _propareSql(sql, ps);
                return await _doSelectReaderAsync(paraSql, dbconn, (DbTransaction?)trans, type, recompile, timeOut, cancellationToken);
            }
            else
            {
                return SelectReader(sql, conn, trans, type, recompile, timeOut, ps);
            }
        }
        public static async ValueTask<IDataReader> SelectReaderFormatAsync(FormattableString sql, IDbConnection conn, IDbTransaction? trans, CommandType type = CommandType.Text, bool recompile = true, int timeOut = DefaultTimeOut)
        {
            return await SelectReaderFormatAsync(CancellationToken.None, sql, conn, trans, type, recompile, timeOut);
        }
        public static async ValueTask<IDataReader> SelectReaderFormatAsync(CancellationToken cancellationToken, FormattableString sql, IDbConnection conn, IDbTransaction? trans, CommandType type = CommandType.Text, bool recompile = true, int timeOut = DefaultTimeOut)
        {
            if (conn is DbConnection dbconn)
            {
                dbconn = LimitConn(dbconn);
                var paraSql = _propareSql(sql);
                return await _doSelectReaderAsync(paraSql, dbconn, (DbTransaction?)trans, type, recompile, timeOut, cancellationToken);
            }
            else
            {
                return SelectReaderFormat(sql, conn, trans, type, recompile, timeOut);
            }
        }
        public static async ValueTask<IDataReader> SelectReaderWithDbParametersAsync(string sql, IDbConnection conn, IDbTransaction? trans, CommandType type = CommandType.Text, bool recompile = true, int timeOut = DefaultTimeOut, params DbParameter[] ps)
        {
            return await SelectReaderWithDbParametersAsync(CancellationToken.None, sql, conn, trans, type, recompile, timeOut, ps);
        }
        public static async ValueTask<IDataReader> SelectReaderWithDbParametersAsync(CancellationToken cancellationToken, string sql, IDbConnection conn, IDbTransaction? trans, CommandType type = CommandType.Text, bool recompile = true, int timeOut = DefaultTimeOut, params IDbDataParameter?[] ps)
        {
            if (conn is DbConnection dbconn)
            {
                dbconn = LimitConn(dbconn);
                return await _doSelectReaderWithDbParametersAsync(sql, dbconn, (DbTransaction?)trans, type, recompile, timeOut,  ps, cancellationToken);
            }
            else
            {
                return SelectReaderWithDbParameters(sql, conn, trans, type, recompile, timeOut, ps);
            }
        }
        public static IDataReader SelectReader(string sql, IDbConnection conn, IDbTransaction? trans, CommandType type = CommandType.Text, bool recompile = true, int timeOut = DefaultTimeOut, params object?[] ps)
        {
            conn = LimitConn(conn);
            var paraSql = _propareSql(sql, ps);
            return _doSelectReader(paraSql, conn, trans, type, recompile, timeOut);
        }
        public static IDataReader SelectReaderFormat(FormattableString sql, IDbConnection conn, IDbTransaction? trans, CommandType type = CommandType.Text, bool recompile = true, int timeOut = DefaultTimeOut)
        {
            conn = LimitConn(conn);
            var paraSql = _propareSql(sql);
            return _doSelectReader(paraSql, conn, trans, type, recompile, timeOut);
        }
        public static IDataReader SelectReaderWithDbParameters(string sql, IDbConnection conn, IDbTransaction? trans, CommandType type = CommandType.Text, bool recompile = true, int timeOut = DefaultTimeOut, params IDbDataParameter?[] ps)
        {
            conn = LimitConn(conn);
            return _doSelectReaderWithDbParameters(sql, conn, trans, type, recompile, timeOut, ps);
        }
    }
}
