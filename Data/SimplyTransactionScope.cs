using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using System.Transactions;
using IsolationLevel = System.Data.IsolationLevel;

namespace  EosCore.Common.Data
{
    internal class SimplyTransactionScope : ITransactionScope
    {
        public bool Commited
        {
            get;
            private set;
        }
        public Exception? Exception
        {
            get;
            private set;
        }
        private bool _disposed;
        private void _disposing()
        {
            if (!_disposed)
            {
                _disposed = true;
                try
                {
                    try
                    {
                        if (!Commited)
                        {
                            _dataAccessor.RollbackTransaction();
                        }
                    }
                    catch (Exception e)
                    {
                        Exception = e;
                        throw;
                    }
                }
                finally
                {
                    _onDispose?.Invoke(this);
                }
                GC.SuppressFinalize(this);
            }
        }
        private async ValueTask _disposingAsync()
        {
            if (!_disposed)
            {
                _disposed = true;
                try
                {
                    try
                    {
                        if (!Commited)
                        {
                            await _dataAccessor.RollbackTransactionAsync(CancellationToken.None);
                        }
                    }
                    catch (Exception e)
                    {
                        Exception = e;
                        throw;
                    }
                }
                finally
                {
                    _onDispose?.Invoke(this);
                }
                GC.SuppressFinalize(this);
            }
        }
        private IDbTransaction? _dbTransaction;

        private DataAccessor _dataAccessor;

        ~SimplyTransactionScope()
        {
            _disposing();
        }

        private SimplyTransactionScope(DataAccessor dataAccessor, Action<SimplyTransactionScope> onDispose, Action<SimplyTransactionScope> onCommit)
        {
            _onDispose = onDispose;
            _onCommite = onCommit;
            _dataAccessor = dataAccessor;
        }

        private SimplyTransactionScope(DataAccessor dataAccessor, IsolationLevel isolationLevel, Action<SimplyTransactionScope> onDispose, Action<SimplyTransactionScope> onCommit)
        {
            _onDispose = onDispose;
            _onCommite = onCommit;
            _dataAccessor = dataAccessor;
        }
        public IDbTransaction Transaction
        {
            get
            {
                return _dbTransaction!;
            }
        }
        public static SimplyTransactionScope Create(DataAccessor dataAccessor, Action<SimplyTransactionScope> onDispose, Action<SimplyTransactionScope> onCommit)
        {
            var ret = new SimplyTransactionScope(dataAccessor, onDispose, onCommit);
            ret._begin();
            return ret;
        }
        public static SimplyTransactionScope Create(DataAccessor dataAccessor, IsolationLevel isolationLevel, Action<SimplyTransactionScope> onDispose, Action<SimplyTransactionScope> onCommit)
        {
            var ret = new SimplyTransactionScope(dataAccessor, isolationLevel, onDispose, onCommit);
            ret._begin(isolationLevel);
            return ret;
        }
        public static async ValueTask<SimplyTransactionScope> CreateAsync(DataAccessor dataAccessor, Action<SimplyTransactionScope> onDispose, Action<SimplyTransactionScope> onCommit, CancellationToken cancellationToken)
        {
            var ret = new SimplyTransactionScope(dataAccessor, onDispose, onCommit);
            await ret._beginAsync(cancellationToken);
            return ret;
        }
        public static async ValueTask<SimplyTransactionScope> CreateAsync(DataAccessor dataAccessor, IsolationLevel isolationLevel, Action<SimplyTransactionScope> onDispose, Action<SimplyTransactionScope> onCommit, CancellationToken cancellationToken)
        {
            var ret = new SimplyTransactionScope(dataAccessor, isolationLevel, onDispose, onCommit);
            await ret._beginAsync(isolationLevel, cancellationToken);
            return ret;
        }
        private void _begin()
        {
            _dbTransaction = _dataAccessor.BeginTransaction();
        }
        private async ValueTask _beginAsync(CancellationToken cancellationToken)
        {
            _dbTransaction = await _dataAccessor.BeginTransactionAsync(cancellationToken);
        }
        private void _begin(IsolationLevel isolationLevel)
        {
            _dbTransaction = _dataAccessor.BeginTransaction(isolationLevel);
        }
        private async ValueTask _beginAsync(IsolationLevel isolationLevel, CancellationToken cancellationToken)
        {
            _dbTransaction = await _dataAccessor.BeginTransactionAsync(isolationLevel, cancellationToken);
        }

        public void Commit()
        {
            if (!_disposed)
            {
                _dataAccessor.CommitTransaction();
                Commited = true;
                _onCommite?.Invoke(this);
            }
        }
        public async Task CommitAsync(CancellationToken cancellationToken)
        {
            if (!_disposed)
            {
                await _dataAccessor.CommitTransactionAsync(cancellationToken);
                Commited = true;
                _onCommite?.Invoke(this);
            }
        }

        private Action<SimplyTransactionScope> _onDispose;
        private Action<SimplyTransactionScope> _onCommite;

        public void Dispose()
        {
            _disposing();
        }

        public async ValueTask DisposeAsync()
        {
            await _disposingAsync();
        }
    }
}
