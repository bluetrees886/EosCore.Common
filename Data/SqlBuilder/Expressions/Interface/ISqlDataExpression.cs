using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading;
using System.Threading.Tasks;

namespace EosCore.Common.Data.SqlBuilder.Expressions
{
    public interface ISqlDataExpression : ISqlExpression
    {
        object? ConfirmData(IDataAccessor dataAccessor);
    }
    public interface ISqlDataAsyncExpression : ISqlExpression
    {
        ValueTask<object?> ConfirmDataAsync(IDataAccessor dataAccessor, CancellationToken cancellationToken = default);
    }
}
