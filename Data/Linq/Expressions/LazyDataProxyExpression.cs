using EosCore.Common.Data.SqlBuilder;
using EosCore.Common.Data.SqlBuilder.Expressions;
using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;
using System.Linq;
using System.Linq.Expressions;
using System.Text;
using System.Threading;
using System.Threading.Tasks;

namespace EosCore.Common.Data.Linq.Expressions
{
    internal class LazyDataProxyExpression : ProxyExpression<ISqlExpression>, ISqlDataExpression
    {
        private Func<ISqlExpression, IDataAccessor, object?> _getData;
        protected virtual object? _data { get; set; }
        private object? _confirmData(IDataAccessor accessor)
        {
            if (_data == null)
            {
                _data = _getData(Expression, accessor);
            }
            return _data;
        }

        public virtual object? ConfirmData(IDataAccessor dataAccessor) => _confirmData(dataAccessor);

        public LazyDataProxyExpression(Func<ISqlExpression, IDataAccessor, object?> getData, ISqlExpression expression)
            : base(expression)
        {
            _getData = getData;
        }
    }
    internal class LazyDataAsyncProxyExpression : LazyDataProxyExpression, ISqlDataAsyncExpression
    {
        private Func<ISqlExpression, IDataAccessor, CancellationToken, ValueTask<object?>> _getDataAsync;
        private async ValueTask<object?> _confirmDataAsync(IDataAccessor accessor, CancellationToken cancellationToken)
        {
            return _data ??= await _getDataAsync(Expression, accessor, cancellationToken);
        }

        public LazyDataAsyncProxyExpression(
            Func<ISqlExpression, IDataAccessor, CancellationToken, ValueTask<object?>> getDataAsync,
            Func<ISqlExpression, IDataAccessor, object?> getData,
            ISqlExpression expression)
            : base(getData, expression)
        {
            _getDataAsync = getDataAsync;
        }

        public virtual ValueTask<object?> ConfirmDataAsync(IDataAccessor dataAccessor, CancellationToken cancellationToken = default) => _confirmDataAsync(dataAccessor, cancellationToken);
    }
}
