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
        private static bool _tryGetDbAdapter(IDbConnection conn, out IDbDataAdapter? dataAdapter)
        {
            if (DataEnvironment.TryGetDbProviderFactory(conn, out IDbProviderFactory? dbProviderFactory) && dbProviderFactory != null)
            {
                dataAdapter = dbProviderFactory.CreateDataAdapter();
                return true;
            }
            if (conn is DbConnection dbconn)
            {
                dataAdapter = DbProviderFactories.GetFactory(dbconn)?.CreateDataAdapter();
                return true;
            }
            dataAdapter = default;
            return false;
        }
        private static IDbDataAdapter _getDataAdapter(IDbConnection conn)
        {
            IDbDataAdapter? dataAdapter;
            if (_tryGetDbAdapter(conn, out dataAdapter) && dataAdapter != null)
                return dataAdapter;
            throw new DataException($"无法创建数据库连接{conn}对象的数据适配器");
        }

        private static DataSet _doSelectDataSet(ProparedSql paraSql, IDbConnection conn, IDbTransaction? trans, CommandType type, bool recompile, int timeOut)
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

                return _sqlExecuteWrape(() =>
                {
                    IDbDataAdapter adapter = _getDataAdapter(conn);
                    adapter.SelectCommand = comm;
                    DataSet dSet = new DataSet();
                    adapter.Fill(dSet);
                    return dSet;
                }, conn, comm.CommandText);
            }
        }
        private static DataSet _doSelectDataSetDbParameters(string sql, IDbConnection conn, IDbTransaction? trans, CommandType type, bool recompile, int timeOut, IDbDataParameter?[] ps)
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

                return _sqlExecuteWrape(() =>
                {
                    IDbDataAdapter adapter = _getDataAdapter(conn);
                    adapter.SelectCommand = comm;
                    DataSet dSet = new DataSet();
                    adapter.Fill(dSet);
                    return dSet;
                }, conn, comm.CommandText);
            }
        }
        public static DataSet SelectDataSetWithDbParameters(string sql, IDbConnection conn, IDbTransaction? trans, CommandType type = CommandType.Text, bool recompile = true, int timeOut = DefaultTimeOut, params IDbDataParameter?[] ps)
        {
            conn = LimitConn(conn);
            return _doSelectDataSetDbParameters(sql, conn, trans, type, recompile, timeOut, ps);
        }
        public static DataSet SelectDataSet(string sql, IDbConnection conn, IDbTransaction? trans, CommandType type = CommandType.Text, bool recompile = true, int timeOut = DefaultTimeOut, params object?[] ps)
        {
            conn = LimitConn(conn);
            var paraSql = _propareSql(sql, ps);
            return _doSelectDataSet(paraSql, conn, trans, type, recompile, timeOut);
        }
        public static DataSet SelectDataSetFormat(FormattableString sql, IDbConnection conn, IDbTransaction? trans, CommandType type = CommandType.Text, bool recompile = true, int timeOut = DefaultTimeOut)
        {
            conn = LimitConn(conn);
            var paraSql = _propareSql(sql);
            return _doSelectDataSet(paraSql, conn, trans, type, recompile, timeOut);
        }
        public static async ValueTask<DataSet> SelectDataSetWithDbParametersAsync(string sql, IDbConnection conn, IDbTransaction? trans, CommandType type = CommandType.Text, bool recompile = true, int timeOut = DefaultTimeOut, params IDbDataParameter?[] ps)
        {
            return await SelectDataSetWithDbParametersAsync(CancellationToken.None, sql, conn, trans, type, recompile, timeOut, ps);
        }
        public static async ValueTask<DataSet> SelectDataSetAsync(string sql, IDbConnection conn, IDbTransaction? trans, CommandType type = CommandType.Text, bool recompile = true, int timeOut = DefaultTimeOut, params object?[] ps)
        {
            return await SelectDataSetAsync(CancellationToken.None, sql, conn, trans, type, recompile, timeOut, ps);
        }
        public static async ValueTask<DataSet> SelectDataSetFormatAsync(FormattableString sql, IDbConnection conn, IDbTransaction? trans, CommandType type = CommandType.Text, bool recompile = true, int timeOut = DefaultTimeOut)
        {
            return await SelectDataSetFormatAsync(CancellationToken.None, sql, conn, trans, type, recompile, timeOut);
        }
        public static async ValueTask<DataSet> SelectDataSetWithDbParametersAsync(CancellationToken cancellationToken, string sql, IDbConnection conn, IDbTransaction? trans, CommandType type = CommandType.Text, bool recompile = true, int timeOut = DefaultTimeOut, params IDbDataParameter?[] ps)
        {
            using (var reader = await SelectReaderWithDbParametersAsync(cancellationToken, sql, conn, trans, type, recompile, timeOut, ps))
            {
                DataSet dSet = new DataSet();
                await foreach (var tb in DataReaderToDataTableAsync(cancellationToken, reader))
                {
                    dSet.Tables.Add(tb);
                }
                return dSet;
            }
        }
        public static async ValueTask<DataSet> SelectDataSetAsync(CancellationToken cancellationToken, string sql, IDbConnection conn, IDbTransaction? trans, CommandType type = CommandType.Text, bool recompile = true, int timeOut = DefaultTimeOut, params object?[] ps)
        {
            using (var reader = await SelectReaderAsync(cancellationToken, sql, conn, trans, type, recompile, timeOut, ps))
            {
                DataSet dSet = new DataSet();
                await foreach (var tb in DataReaderToDataTableAsync(cancellationToken, reader))
                {
                    dSet.Tables.Add(tb);
                }
                return dSet;
            }
        }
        public static async ValueTask<DataSet> SelectDataSetFormatAsync(CancellationToken cancellationToken, FormattableString sql, IDbConnection conn, IDbTransaction? trans, CommandType type = CommandType.Text, bool recompile = true, int timeOut = DefaultTimeOut)
        {
            using (var reader = await SelectReaderFormatAsync(cancellationToken, sql, conn, trans, type, recompile, timeOut))
            {
                DataSet dSet = new DataSet();
                await foreach (var tb in DataReaderToDataTableAsync(cancellationToken, reader))
                {
                    dSet.Tables.Add(tb);
                }
                return dSet;
            }
        }
    }
}
