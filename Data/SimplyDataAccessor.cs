using System;
using System.Collections.Generic;
using System.Data;
using System.Data.Common;
using System.Linq;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using System.Transactions;
using IsolationLevel = System.Data.IsolationLevel;

namespace  EosCore.Common.Data
{
    internal class SimplyDataAccessor : IDataAccessor
    {
        private DataAccessor _dataAccessor;
        private bool _disposed;
        private void _doClosingEvent()
        {
            try
            {
                DataAccessorClosing?.Invoke(this);
            }
            catch
            {
            }
        }
        private void _doClosedEvent()
        {
            try
            {
                DataAccessorClosed?.Invoke(this);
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
                    _doClosingEvent();
                    _dataAccessor.Close();
                    _doClosedEvent();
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
                    _doClosingEvent();
                    await _dataAccessor.CloseAsync(CancellationToken.None);
                    _doClosedEvent();
                    GC.SuppressFinalize(this);
                    _doDisposedEvent();
                }
            }
        }

        ~SimplyDataAccessor()
        {
            _dispose(false);
        }


        public IDbConnection DbConnection
        {
            get
            {
                return _dataAccessor.DbConnection;
            }
        }

        public void Dispose()
        {
            _dispose(true);
        }

        private SimplyDataAccessor(DataAccessor dataAccessor)
        {
            if (dataAccessor == null)
                throw new ArgumentNullException(nameof(dataAccessor));
            _dataAccessor = dataAccessor;
            //_dataAccessor.DataAccessorBeginTransaction += _dataAccessor_DataAccessorBeginTransaction;
            //_dataAccessor.DataAccessorEndTransaction += _dataAccessor_DataAccessorEndTransaction;
            //_dataAccessor.DataAccessorDisposed += _dataAccessor_DataAccessorDisposed;
            //_dataAccessor.DataAccessorCommitTransaction += _dataAccessor_DataAccessorCommitTransaction;
        }

        public static SimplyDataAccessor Create(DataAccessor dataAccessor)
        {
            var ret = new SimplyDataAccessor(dataAccessor);
            dataAccessor.Open();
            return ret;
        }
        public static async ValueTask<SimplyDataAccessor> CreateAsync(DataAccessor dataAccessor, CancellationToken cancellationToken)
        {
            var ret = new SimplyDataAccessor(dataAccessor);
            await dataAccessor.OpenAsync(cancellationToken);
            return ret;
        }

        //private void _dataAccessor_DataAccessorDisposed(object sender)
        //{
        //    _doDataAccessorDisposed();
        //}

        //private void _dataAccessor_DataAccessorBeginTransaction(object sender, IDbTransaction transaction)
        //{
        //    _doDataAccessorBeginTransaction(transaction);
        //}

        //private void _dataAccessor_DataAccessorCommitTransaction(object sender, IDbTransaction transaction)
        //{
        //    _doDataAccessorCommitTransaction(transaction);
        //}
        //void _dataAccessor_DataAccessorEndTransaction(object sender, IDbTransaction transaction, bool rollbacked, Exception exception)
        //{
        //    _doDataAccessorEndTransaction(transaction, rollbacked, exception);
        //}
        //private void _doDataAccessorCallBeginTransaction(IDbTransaction transaction)
        //{
        //    DataAccessorCallBeginTransaction?.Invoke(this, transaction);
        //}
        //private void _doDataAccessorCallEndTransaction(IDbTransaction transaction)
        //{
        //    DataAccessorCallEndTransaction?.Invoke(this, transaction);
        //}
        //private void _doDataAccessorCallCommitTransaction(IDbTransaction transaction)
        //{
        //    DataAccessorCallCommitTransaction?.Invoke(this, transaction);
        //}
        //private void _doDataAccessorDisposed()
        //{
        //    DataAccessorDisposed?.Invoke(this);
        //}
        private void _doDataAccessorEndTransaction(IDbTransaction transaction, bool rollbacked, Exception? exception)
        {
            DataAccessorEndTransaction?.Invoke(this, transaction, rollbacked, exception);
        }

        private void _doDataAccessorCommitTransaction(IDbTransaction transaction)
        {
            DataAccessorCommitTransaction?.Invoke(this, transaction);
        }
        private void _doDataAccessorBeginTransaction(IDbTransaction transaction)
        {
            DataAccessorBeginTransaction?.Invoke(this, transaction);
        }

        public ITransactionScope BeginTransaction()
        {
            var scope = SimplyTransactionScope.Create(
                _dataAccessor,
                (sp) => _doDataAccessorEndTransaction(sp.Transaction, !sp.Commited, sp.Exception),
                (sp) => _doDataAccessorCommitTransaction(sp.Transaction));
            _doDataAccessorBeginTransaction(scope.Transaction);
            return scope;
        }

        public ITransactionScope BeginTransaction(IsolationLevel isolationLevel)
        {
            var scope = SimplyTransactionScope.Create(
                _dataAccessor,
                isolationLevel,
                (sp) => _doDataAccessorEndTransaction(sp.Transaction, !sp.Commited, sp.Exception),
                (sp) => _doDataAccessorCommitTransaction(sp.Transaction));
            _doDataAccessorBeginTransaction(scope.Transaction);
            return scope;
        }
        public async ValueTask<ITransactionScope> BeginTransactionAsync(CancellationToken cancellationToken)
        {
            var scope = await SimplyTransactionScope.CreateAsync(
                _dataAccessor,
                (sp) => _doDataAccessorEndTransaction(sp.Transaction, !sp.Commited, sp.Exception),
                (sp) => _doDataAccessorCommitTransaction(sp.Transaction),
                cancellationToken);
            _doDataAccessorBeginTransaction(scope.Transaction);
            return scope;
        }

        public async ValueTask<ITransactionScope> BeginTransactionAsync(IsolationLevel isolationLevel, CancellationToken cancellationToken)
        {
            var scope = await SimplyTransactionScope.CreateAsync(
                _dataAccessor,
                isolationLevel,
                (sp) => _doDataAccessorEndTransaction(sp.Transaction, !sp.Commited, sp.Exception),
                (sp) => _doDataAccessorCommitTransaction(sp.Transaction),
                cancellationToken);
            _doDataAccessorBeginTransaction(scope.Transaction);
            return scope;
        }

        public IDbTransaction? Transaction
        {
            get
            {
                return _dataAccessor.Transaction;
            }
        }
        public bool TransactionRollbacked
        {
            get
            {
                if (_dataAccessor == null)
                    throw new InvalidOperationException("inner data accessor is null");
                return _dataAccessor.TransactionRollbacked;
            }
        }
        public int TransactionCount
        {
            get
            {
                return _dataAccessor.TransactionCount;
            }
        }
        public int ConnectCount
        {
            get
            {
                return _dataAccessor.ConnectCount;
            }
        }
        public bool Disposed
        {
            get
            {
                return _dataAccessor.Disposed || _disposed;
            }
        }

        public IDbDataAccessor Inner => _dataAccessor;
        public bool IsWraped => true;

        public string ProviderName => _dataAccessor.ProviderName;

        //public event DataAccessorDisposedDelegate DataAccessorCallDisposed;
        //public event DataAccessorProcessTransactionDelegate DataAccessorCallBeginTransaction;
        //public event DataAccessorProcessTransactionDelegate DataAccessorCallEndTransaction;
        //public event DataAccessorProcessTransactionDelegate DataAccessorCallCommitTransaction;

        public event DataAccessorDelegate? DataAccessorClosing;
        public event DataAccessorDelegate? DataAccessorClosed;
        public event DataAccessorDelegate? DataAccessorDisposing;
        public event DataAccessorDelegate? DataAccessorDisposed;
        public event DataAccessorBeginTransactionDelegate? DataAccessorBeginTransaction;
        public event DataAccessorEndTransactionDelegate? DataAccessorEndTransaction;
        public event DataAccessorCommitTransactionDelegate? DataAccessorCommitTransaction;


        public void Waitfor()
        {
            _dataAccessor.Waitfor();
        }

        public IDbCommand? CreateCommand()
        {
            return ((IDbProviderFactory)_dataAccessor).CreateCommand();
        }

        public IDbConnection? CreateConnection()
        {
            return ((IDbProviderFactory)_dataAccessor).CreateConnection();
        }

        public IDbDataAdapter? CreateDataAdapter()
        {
            return ((IDbProviderFactory)_dataAccessor).CreateDataAdapter();
        }

        public IDbDataParameter? CreateParameter()
        {
            return ((IDbProviderFactory)_dataAccessor).CreateParameter();
        }

        public string GetDataSource(IDbConnection conn)
        {
            return ((IDbProviderFactory)_dataAccessor).GetDataSource(conn);
        }

        public string GetServerVersion(IDbConnection conn)
        {
            return ((IDbProviderFactory)_dataAccessor).GetServerVersion(conn);
        }

        public async ValueTask DisposeAsync()
        {
            await _disposeAsync(true);
        }
    }
}
