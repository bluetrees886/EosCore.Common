using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EosCore.Common.Data
{
    public delegate void DataAccessorDelegate(object sender);
    public delegate void DataAccessorProcessTransactionDelegate(object sender, IDbTransaction transaction);
    public delegate void DataAccessorBeginTransactionDelegate(object sender, IDbTransaction transaction);
    public delegate void DataAccessorEndTransactionDelegate(object sender, IDbTransaction transaction, bool rollbacked, Exception? exception);
    public delegate void DataAccessorCommitTransactionDelegate(object sender, IDbTransaction transaction);
    public interface IDbDataAccessor : IDisposable, IDbProviderFactory, IAsyncDisposable
    {
        //event DataAccessorDisposedDelegate DataAccessorCallDisposed;
        //event DataAccessorProcessTransactionDelegate DataAccessorCallBeginTransaction;
        //event DataAccessorProcessTransactionDelegate DataAccessorCallEndTransaction;
        //event DataAccessorProcessTransactionDelegate DataAccessorCallCommitTransaction;
        event DataAccessorDelegate? DataAccessorClosing;
        event DataAccessorDelegate? DataAccessorClosed;
        event DataAccessorDelegate? DataAccessorDisposing;
        event DataAccessorDelegate? DataAccessorDisposed;
        event DataAccessorBeginTransactionDelegate? DataAccessorBeginTransaction;
        event DataAccessorEndTransactionDelegate? DataAccessorEndTransaction;
        event DataAccessorCommitTransactionDelegate? DataAccessorCommitTransaction;
        IDbConnection DbConnection
        {
            get;
        }

        IDbTransaction? Transaction
        {
            get;
        }
        void Waitfor();
        bool TransactionRollbacked
        {
            get;
        }
        int TransactionCount
        {
            get;
        }
        int ConnectCount
        {
            get;
        }
        bool Disposed
        {
            get;
        }
    }
}
