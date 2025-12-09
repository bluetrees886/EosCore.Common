using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Data;
using System.Data.Common;
using System.Threading.Tasks;
using System.Threading;

namespace  EosCore.Common.Data
{
    public interface IDataAccessor : IDbDataAccessor
    {
        ITransactionScope BeginTransaction();
        ITransactionScope BeginTransaction(IsolationLevel isolationLevel);
        ValueTask<ITransactionScope> BeginTransactionAsync(CancellationToken cancellationToken);
        ValueTask<ITransactionScope> BeginTransactionAsync(IsolationLevel isolationLevel, CancellationToken cancellationToken);
    }
}
