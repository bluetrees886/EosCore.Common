using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Data.Common;
using System.Data;
using System.Threading.Tasks;
using System.Threading;

namespace  EosCore.Common.Data
{
    public interface ITransactionScope : IDisposable, IAsyncDisposable
    {
        IDbTransaction Transaction
        {
            get;
        }

        void Commit();
        Task CommitAsync(CancellationToken cancellationToken);
    }
}
