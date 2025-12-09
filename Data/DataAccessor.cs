using System;
using System.Collections.Generic;
using System.Data;
using System.Data.Common;
using System.Linq;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading;
using System.Threading.Tasks;
using System.Transactions;
using IsolationLevel = System.Data.IsolationLevel;
namespace EosCore.Common.Data
{
    internal class DataAccessor : IDisposable, IDbDataAccessor, IAsyncDisposable
    {
        private DataSession _session;
        private ManualResetEventSlim? _closedEvent;

        private bool _transactionRollbacked;
        private int _transactionCount;
        private volatile int _connectCount;

        private bool _disposed;
        private string _providerName;
        private string _connectionString;
        private volatile IDbTransaction? _transaction;
        private volatile IDbConnection? _connection;
        private object _connectionLocker = new object();

        private void _doClosingEvent(DataAccessorDelegate? dataAccessorClosing)
        {
            try
            {
                dataAccessorClosing?.Invoke(this);
            }
            catch
            {
            }
        }
        private void _doClosedEvent(DataAccessorDelegate? dataAccessorClosed)
        {
            try
            {
                dataAccessorClosed?.Invoke(this);
            }
            catch
            {
            }
        }
        private void _doDisposingEvent()
        {
            try
            {
                DataAccessorDisposing?.Invoke(this);
            }
            catch
            {
            }
        }
        private void _doDisposedEvent()
        {
            try
            {
                DataAccessorDisposed?.Invoke(this);
            }
            catch
            {
            }
        }
        private void _dispose(bool disposing)
        {
            if (!_disposed)
            {
                _disposed = true;
                //主动dispose调用dispose的事件，析构函数调用的不调用，
                //处于析构函数中意味着所有资源都不可使用，这时候调用dispose的事件反而容易引起费解
                if (disposing)
                {
                    _doDisposingEvent();
                    _forceClose();
                    //_closedEvent dispose 不调用Set，表示和主动Close的区别，也不设置为null，表示可以继续使用Waitfor
                    if (_closedEvent != null)
                    {
                        _closedEvent.Dispose();
                    }
                    GC.SuppressFinalize(this);
                    _doDisposedEvent();
                }
            }
        }
        private async ValueTask _disposeAsync(bool disposing)
        {
            if (!_disposed)
            {
                _disposed = true;
                //主动dispose调用dispose的事件，析构函数调用的不调用，
                //处于析构函数中意味着所有资源都不可使用，这时候调用dispose的事件反而容易引起费解
                if (disposing)
                {
                    _doDisposingEvent();
                    await _forceCloseAsync(CancellationToken.None);
                    //_closedEvent dispose 不调用Set，表示和主动Close的区别，也不设置为null，表示可以继续使用Waitfor
                    if (_closedEvent != null)
                    {
                        _closedEvent.Dispose();
                    }
                    GC.SuppressFinalize(this);
                    _doDisposedEvent();
                }
            }
        }
        private IDbConnection _openConnection()
        {
            IDbConnection conn = CreateConnection();
            if (string.IsNullOrEmpty(_userId))
                _userId = _session.DataSessionContext.UserId;
            _setUserId(_userId, conn, null);
            _doDataAccessorOpenConnectionEvent(conn);
            return conn;
        }
        private void _disposeConnection(IDbConnection conn)
        {
            conn.Dispose();
            _doDataAccessorCloseConnectionEvent(conn);
        }
        private async ValueTask _disposeConnectionAsync(IDbConnection conn)
        {
            if (conn is IAsyncDisposable dbConn)
                await dbConn.DisposeAsync();
            else
                conn.Dispose();
            _doDataAccessorCloseConnectionEvent(conn);
        }
        public IDbConnection DbConnection
        {
            get
            {
                if (_connection == null)
                {
                    Monitor.Enter(_connectionLocker);
                    try
                    {
                        if (_connection == null)
                        {
                            _connection = _openConnection();
                        }
                    }
                    finally
                    {
                        Monitor.Exit(_connectionLocker);
                    }
                }
                return _connection;
            }
        }
        //private Regex _olapUserMatch = new Regex(@"User\s+ID\s*=\s*(?<user>.*?)\s*(;+.*$|$)", RegexOptions.Compiled | RegexOptions.IgnoreCase);
        //private Regex _olapPasswordMatch = new Regex(@"Password\s*=\s*(?<pass>.*?)\s*(;+.*$|$)", RegexOptions.Compiled | RegexOptions.IgnoreCase);
        //private ImpersonateUser olapUserAccount = null;
        private IDbProviderFactory? _clientFactory;
        private object _clientFactoryLocker = new object();
        public IDbProviderFactory GetFactory()
        {
            if (_clientFactory == null)
            {
                lock (_clientFactoryLocker)
                {
                    if (_clientFactory == null)
                    {
                        if (!DataEnvironment.TryGetDbProviderFactory(_providerName, out _clientFactory))
                        {
                            _clientFactory = new DbClientFactory(_providerName, DbProviderFactories.GetFactory(_providerName), null, null);
                        }
                    }
                }
            }
            return _clientFactory;
        }
        public IDbConnection CreateConnection()
        {
            var factory = GetFactory();
            var conn = factory.CreateConnection();
            if (conn == null)
                throw new InvalidOperationException($"cann't create db connection!, providerName is {factory.ProviderName}");
            conn.ConnectionString = _connectionString;
            LimitServicesManager.DecideDBsLimit(factory.GetDataSource(conn));
            return conn;
            //switch (_providerName)
            //{
            //    case "MSOLAP":
            //        AdomdConnection mbconn = new AdomdConnection();
            //        mbconn.ConnectionString = _connectionString;
            //        //Match userName = _olapUserMatch.Match(_connectionString);
            //        //Match password = _olapPasswordMatch.Match(_connectionString);
            //        //if (userName.Success && password.Success)
            //        //{
            //        //    IEnumerable<string> fullUserName = userName.Groups["user"].Value.Split('\\').Reverse();

            //        //    olapUserAccount = new ImpersonateUser(fullUserName.FirstOrDefault(), fullUserName.Skip(1).FirstOrDefault(), password.Groups["pass"].Value, ImpersonateUser.LOGON32_LOGON_INTERACTIVE);
            //        //}
            //        LimitServicesManager.DecideDBsLimit(mbconn.GetDataSource());
            //        return mbconn;
            //    default:
            //        DbConnection conn = (string.IsNullOrWhiteSpace(_providerName) ? System.Data.SqlClient.SqlClientFactory.Instance : DbProviderFactories.GetFactory(_providerName)).CreateConnection();
            //        conn.ConnectionString = _connectionString;
            //        LimitServicesManager.DecideDBsLimit(conn.DataSource);
            //        return conn;
            //}
        }
        public IDataAdapter? CreateDataAdapter()
        {
            return GetFactory().CreateDataAdapter();
        }
        private void _setUserId(string userId, IDbConnection conn, IDbTransaction? trans)
        {
            try
            {
                if (!string.IsNullOrEmpty(userId))
                {
                    DbHelper.ExecuteNonQuery("EXEC sp_set_session_context N'UId', @uid;", conn, trans, CommandType.Text, false, -1, new KeyValuePair<string, object?>("uid", userId));
                }
            }
            catch
            {

            }
        }
        private string _userId;
        public DataAccessor(DataSession session, string? providerName, string? connectionString, bool useWaitEvent = true, string userId = "")
        {
            _session = session;
            if (string.IsNullOrEmpty(providerName))
                providerName = DataEnvironment.DefaultDbProviderName;
            _providerName = providerName;
            if (string.IsNullOrEmpty(connectionString))
                throw new ArgumentException("链接字符串不能为空", nameof(connectionString));
            _connectionString = connectionString;
            if (useWaitEvent)
                _closedEvent = new System.Threading.ManualResetEventSlim(true);
            _userId = userId;
        }

        public void Dispose()
        {
            _dispose(true);
        }

        ~DataAccessor()
        {
            _dispose(false);
        }

        public event DataAccessorDelegate? DataAccessorClosing;
        public event DataAccessorDelegate? DataAccessorClosed;
        public event DataAccessorDelegate? DataAccessorDisposing;
        public event DataAccessorDelegate? DataAccessorDisposed;
        public event DataAccessorBeginTransactionDelegate? DataAccessorBeginTransaction;
        public event DataAccessorEndTransactionDelegate? DataAccessorEndTransaction;
        public event DataAccessorCommitTransactionDelegate? DataAccessorCommitTransaction;

        public bool TransactionRollbacked
        {
            get
            {
                return _transactionRollbacked;
            }
        }
        public int TransactionCount
        {
            get
            {
                return _transactionCount;
            }
        }
        public int ConnectCount
        {
            get
            {
                return _connectCount;
            }
        }

        public bool Disposed
        {
            get
            {
                return _disposed;
            }
        }

        public IDbConnection Connection
        {
            get
            {
                return DbConnection;
            }
        }

        private void _doDataAccessorOpenConnectionEvent(IDbConnection connection)
        {
            _session.NotifyOpenConnection(connection, this);
        }

        private void _doDataAccessorCloseConnectionEvent(IDbConnection connection)
        {
            _session.NotifyCloseConnection(connection, this);
        }
        private void _doDataAccessorBeginTransactionEvent(IDbTransaction transaction)
        {
            _session.NotifyBeginTransaction(transaction, this);
            DataAccessorBeginTransaction?.Invoke(this, transaction);
        }

        private void _doDataAccessorEndTransactionEvent(IDbTransaction transaction, bool transactionRollbacked, Exception? exception)
        {
            DataAccessorEndTransaction?.Invoke(this, transaction, transactionRollbacked, exception);
            _session.NotifyEndTransaction(transaction, transactionRollbacked, exception, this);
        }
        private void _doDataAccessorCommitTransactionEvent(IDbTransaction transaction)
        {
            DataAccessorCommitTransaction?.Invoke(this, transaction);
            _session.NotifyCommitTransaction(transaction);
        }

        public IDbTransaction BeginTransaction()
        {
            if (_transaction == null)
            {
                _transaction = DbConnection.BeginTransaction();
                _doDataAccessorBeginTransactionEvent(_transaction);
                _transactionRollbacked = false;
                _transactionCount = 1;
            }
            else
            {
                _transactionCount++;
            }
            return _transaction;
        }

        public IDbTransaction BeginTransaction(IsolationLevel isolationLevel)
        {
            if (_transaction == null)
            {
                _transaction = DbConnection.BeginTransaction(isolationLevel);
                _doDataAccessorBeginTransactionEvent(_transaction);
                _transactionRollbacked = false;
                _transactionCount = 1;
            }
            else
            {
                _transactionCount++;
            }
            return _transaction;
        }
        public async ValueTask<IDbTransaction> BeginTransactionAsync(CancellationToken cancellationToken)
        {
            if (_transaction == null)
            {
                if (DbConnection is DbConnection dbConnection)
                    _transaction = await dbConnection.BeginTransactionAsync(cancellationToken);
                else
                    _transaction = DbConnection.BeginTransaction();
                _doDataAccessorBeginTransactionEvent(_transaction);
                _transactionRollbacked = false;
                _transactionCount = 1;
            }
            else
            {
                _transactionCount++;
            }
            return _transaction;
        }
        public async ValueTask<IDbTransaction> BeginTransactionAsync(IsolationLevel isolationLevel, CancellationToken cancellationToken)
        {
            if (_transaction == null)
            {
                if(DbConnection is DbConnection dbConnection)
                    _transaction = await dbConnection.BeginTransactionAsync(isolationLevel, cancellationToken);
                else
                    _transaction = DbConnection.BeginTransaction(isolationLevel);
                _doDataAccessorBeginTransactionEvent(_transaction);
                _transactionRollbacked = false;
                _transactionCount = 1;
            }
            else
            {
                _transactionCount++;
            }
            return _transaction;
        }

        internal void endTransaction()
        {
            _transactionCount--;
            if (_transactionCount == 0)
            {
                _forceEndTransaction();
            }
        }
        internal async ValueTask endTransactionAsync(CancellationToken cancellationToken)
        {
            _transactionCount--;
            if (_transactionCount == 0)
            {
                await _forceEndTransactionAsync(cancellationToken);
            }
        }

        private void _forceEndTransaction(bool rollback = false)
        {
            Exception? exception = null;
            var trans = _transaction;
            _transaction = null;
            if (trans != null)
            {
                try
                {
                    try
                    {
                        if (!rollback && trans.Connection != null && trans.Connection.State == ConnectionState.Open)
                        {
                            if (!_transactionRollbacked)
                            {
                                trans.Commit();
                                _doDataAccessorCommitTransactionEvent(trans);
                            }
                        }
                        else
                        {
                            _transactionRollbacked = true;
                        }
                    }
                    catch (Exception e)
                    {
                        exception = e;
                        _transactionRollbacked = true;
                        throw;
                    }
                }
                finally
                {
                    _doDataAccessorEndTransactionEvent(trans, _transactionRollbacked, exception);
                    trans.Dispose();
                }
            }
        }
        private async ValueTask _forceEndTransactionAsync(CancellationToken cancellationToken, bool rollback = false)
        {
            Exception? exception = null;
            var trans = _transaction;
            _transaction = null;
            if (trans != null)
            {
                try
                {
                    try
                    {
                        if (!rollback && trans.Connection != null && trans.Connection.State == ConnectionState.Open)
                        {
                            if (!_transactionRollbacked)
                            {
                                if(trans is DbTransaction dbtrans)
                                    await dbtrans.CommitAsync(cancellationToken);
                                else
                                    trans.Commit();
                                _doDataAccessorCommitTransactionEvent(trans);
                            }
                        }
                        else
                        {
                            _transactionRollbacked = true;
                        }
                    }
                    catch (Exception e)
                    {
                        exception = e;
                        _transactionRollbacked = true;
                        throw;
                    }
                }
                finally
                {
                    _doDataAccessorEndTransactionEvent(trans, _transactionRollbacked, exception);
                    trans.Dispose();
                }
            }
        }

        public IDbTransaction? Transaction
        {
            get
            {
                return _transaction;
            }
        }

        public void CommitTransaction()
        {
            endTransaction();
        }

        public void RollbackTransaction()
        {
            _transactionRollbacked = true;
            endTransaction();
        }

        public async ValueTask CommitTransactionAsync(CancellationToken cancellationToken)
        {
            await endTransactionAsync(cancellationToken);
        }

        public async ValueTask RollbackTransactionAsync(CancellationToken cancellationToken)
        {
            _transactionRollbacked = true;
            await endTransactionAsync(cancellationToken);
        }

        public void Open()
        {
            _connectCount++;
            if (_connectCount == 1)
            {
                var conn = Connection;
                if (conn.State == ConnectionState.Closed)
                {
                    conn.Open();
                    if (string.IsNullOrEmpty(_userId))
                        _userId = _session.DataSessionContext.UserId;
                    _setUserId(_userId, conn, null);
                }
                if (_closedEvent != null)
                    _closedEvent.Reset();
            }
        }
        public async ValueTask OpenAsync(CancellationToken cancellationToken)
        {
            _connectCount++;
            if (_connectCount == 1)
            {
                var conn = Connection;
                if (conn.State == ConnectionState.Closed)
                {
                    if (conn is DbConnection dbConn)
                        await dbConn.OpenAsync(cancellationToken);
                    else
                        conn.Open();
                    if (string.IsNullOrEmpty(_userId))
                        _userId = _session.DataSessionContext.UserId;
                    _setUserId(_userId, conn, null);
                }
                if (_closedEvent != null)
                    _closedEvent.Reset();
            }
        }

        /// <summary>
        /// 关闭数据库连接，不是实际关闭链接，而是减少计数，计数为0才实际关闭
        /// </summary>
        public void Close()
        {
            _connectCount--;
            if (_connectCount == 0)
            {
                _forceClose();
            }
        }
        public async ValueTask CloseAsync(CancellationToken cancellationToken)
        {
            _connectCount--;
            if (_connectCount == 0)
            {
                await _forceCloseAsync(cancellationToken);
            }
        }
        private void _forceClose()
        {
            var dataAccessorClosing = DataAccessorClosing;
            var dataAccessorClosed = DataAccessorClosed;
            //清理除了Dispose类之外的事件，否则这个对象重用后导致前次事件挂接依旧被触发，通常用户在这些事件中还会继续访问数据库，导致反复触发Close事件
            DataAccessorClosing = null;
            DataAccessorClosed = null;
            try
            {
                try
                {
                    _doClosingEvent(dataAccessorClosing);
                    if (_closedEvent != null)
                        _closedEvent.Set();
                }
                finally
                {
                    Monitor.Enter(_connectionLocker);
                    try
                    {
                        _forceEndTransaction(true);
                        if (_connection != null)
                        {
                            try
                            {
                                //_connection.Close();
                                //这里Close和Dispose目前是没有很大差别的，不过Dispose后就不应该再次Open。
                                //为了保持队形，既然要置空就先Dispose吧。
                                //类库为了兼容老代码（大量的代码都是Close然后把Dispose的事情留给了GC）将来应该也不会把Close和Dispose搞得差异很大。
                                _disposeConnection(_connection);
                            }
                            finally
                            {
                                //链接置空，再次打开时创建新链接，链接可能由于各种原因出现故障不适合重用，可能无法消除这些故障导致重用后的链接不能正常工作，其中一种影响是数据库服务端断开链接，
                                //出现异常后connection对象状态存有问题，如果重用就可能无法再次正常链接数据库。系统连接池重用正常的链接也是非常繁琐的，通常发生异常的链接都会被链接池抛弃而不会再次重用，
                                //但在应用层面，封装导致无法探测数据库异常，所以也无法主动的去控制链接的生存周期，所以直接置空，把重用交给链接池去完成。
                                _connection = null;
                                _doClosedEvent(dataAccessorClosed);
                            }
                        }
                    }
                    finally
                    {
                        Monitor.Exit(_connectionLocker);
                    }
                }
            }
            finally
            {
                //关闭后即等同于新的对象，需要清理
                _clear();
            }
        }
        private async ValueTask _forceCloseAsync(CancellationToken cancellationToken)
        {
            var dataAccessorClosing = DataAccessorClosing;
            var dataAccessorClosed = DataAccessorClosed;
            //清理除了Dispose类之外的事件，否则这个对象重用后导致前次事件挂接依旧被触发，通常用户在这些事件中还会继续访问数据库，导致反复触发Close事件
            DataAccessorClosing = null;
            DataAccessorClosed = null;
            try
            {
                try
                {
                    _doClosingEvent(dataAccessorClosing);
                    if (_closedEvent != null)
                        _closedEvent.Set();
                }
                finally
                {
                    Monitor.Enter(_connectionLocker);
                    try
                    {
                        await _forceEndTransactionAsync(cancellationToken, true);
                        if (_connection != null)
                        {
                            try
                            {
                                //_connection.Close();
                                //这里Close和Dispose目前是没有很大差别的，不过Dispose后就不应该再次Open。
                                //为了保持队形，既然要置空就先Dispose吧。
                                //类库为了兼容老代码（大量的代码都是Close然后把Dispose的事情留给了GC）将来应该也不会把Close和Dispose搞得差异很大。
                                await _disposeConnectionAsync(_connection);
                            }
                            finally
                            {
                                //链接置空，再次打开时创建新链接，链接可能由于各种原因出现故障不适合重用，可能无法消除这些故障导致重用后的链接不能正常工作，其中一种影响是数据库服务端断开链接，
                                //出现异常后connection对象状态存有问题，如果重用就可能无法再次正常链接数据库。系统连接池重用正常的链接也是非常繁琐的，通常发生异常的链接都会被链接池抛弃而不会再次重用，
                                //但在应用层面，封装导致无法探测数据库异常，所以也无法主动的去控制链接的生存周期，所以直接置空，把重用交给链接池去完成。
                                _connection = null;
                                _doClosedEvent(dataAccessorClosed);
                            }
                        }
                    }
                    finally
                    {
                        Monitor.Exit(_connectionLocker);
                    }
                }
            }
            finally
            {
                //关闭后即等同于新的对象，需要清理
                _clear();
            }
        }
        private void _clear()
        {
            _transaction = null;
            _connection = null;
            _connectCount = 0;
            _transactionCount = 0;
            //清理Dispose外事件，以便重用
            DataAccessorClosing = null;
            DataAccessorClosed = null;
            DataAccessorBeginTransaction = null;
            DataAccessorEndTransaction = null;
            DataAccessorCommitTransaction = null;
        }
        public void Waitfor()
        {
            if (_closedEvent != null)
                _closedEvent.Wait();
            else
                while (_connectCount > 0)
                    Thread.Sleep(50);
        }

        public IDbCommand? CreateCommand()
        {
            return GetFactory().CreateCommand();
        }

        IDbDataAdapter? IDbProviderFactory.CreateDataAdapter()
        {
            return GetFactory().CreateDataAdapter();
        }

        public IDbDataParameter? CreateParameter()
        {
            return GetFactory().CreateParameter();
        }

        public string GetDataSource(IDbConnection conn)
        {
            return GetFactory().GetDataSource(conn);
        }

        public string GetServerVersion(IDbConnection conn)
        {
            return GetFactory().GetServerVersion(conn);
        }

        public void Commit()
        {
            CommitTransaction();
        }
        public async ValueTask CommitAsync(CancellationToken cancellationToken)
        {
            await CommitTransactionAsync(cancellationToken);
        }

        public async ValueTask DisposeAsync()
        {
            await _disposeAsync(true);
        }

        public bool IsWraped => false;

        public string ProviderName => _providerName;
    }
}
