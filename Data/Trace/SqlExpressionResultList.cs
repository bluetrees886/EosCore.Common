using EosCore.Common.Data.SqlBuilder.Base;
using EosCore.Common.Data.SqlBuilder.Expressions;
using System;
using System.Collections;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EosCore.Common.Data.Trace
{
    internal class SqlExpressionEmptyResultList : ISqlExpressionResultList, IEnumerable<ISqlExpressionResult>
    {
        private IEnumerable<ISqlExpressionResult> _empty = Enumerable.Empty<ISqlExpressionResult>();
        public static ISqlExpressionResultList Instance { get; } = new SqlExpressionEmptyResultList();
        public ISqlExpressionResult Add(ISqlExpression expression, params string[] keys)
        {
            return new SqlExpressionEmptyResult(expression);
        }

        public IEnumerator<ISqlExpressionResult> GetEnumerator()
        {
            return _empty.GetEnumerator();
        }
        IEnumerator IEnumerable.GetEnumerator()
        {
            return ((IEnumerable)_empty).GetEnumerator();
        }
    }
    internal class SqlExpressionEmptyResult : ProxyExpression<ISqlExpression>, ISqlExpressionResult, ISqlExpressionProxy
    {
        public void Accept(object? value)
        {
        }

        public object? Result()
        {
            return default;
        }

        public bool TryGet(string key, out object? value)
        {
            value = default;
            return false;
        }

        public SqlExpressionEmptyResult(ISqlExpression expression) : base(expression)
        {
        }
    }
    internal class SqlExpressionResultList : ISqlExpressionResultList, IEnumerable<ISqlExpressionResult>
    {
        private List<ISqlExpressionResult> _list = new List<ISqlExpressionResult>();
        public ISqlExpressionResult Add(ISqlExpression expression, params string[] keys)
        {
            var result = expression.Result(keys);
            _list.Add(result);
            return result;
        }
        public IEnumerator<ISqlExpressionResult> GetEnumerator()
        {
            return ((IEnumerable<ISqlExpressionResult>)_list).GetEnumerator();
        }
        IEnumerator IEnumerable.GetEnumerator()
        {
            return ((IEnumerable)_list).GetEnumerator();
        }
    }
    internal class SqlExpressionResult : ProxyExpression<ISqlExpression>, ISqlExpressionResult, ISqlExpressionProxy
    {
        private Dictionary<string, object?> _results;
        private string[] _keys;
        private object? _result;
        private void _refreshResultKey(object? result)
        {
            _results.Clear();
            if (result != null)
            {
                if (result is IEnumerable<dynamic> rlist)
                {
                    _refreshResultKey(rlist.FirstOrDefault());
                }
                else
                {
                    foreach (var key in _keys)
                    {
                        _results[key] = Dynamic.DynamicInvoker.InvokeGetMember(result, key);
                    }
                }
            }
        }
        public SqlExpressionResult(ISqlExpression expression, params string[] keys) : base(expression)
        {
            _result = default;
            _keys = keys;
            _results = new Dictionary<string, object?>(_keys.Length);
        }
        public object? Result()
        {
            return _result;
        }
        public void Accept(object? value)
        {
            _result = value;
            _refreshResultKey(_result);
        }

        public bool TryGet(string key, out object? value)
        {
            return _results.TryGetValue(key, out value);
        }
    }
    internal class SqlExpressionMaskResult : ProxyExpression<ISqlExpression>, ISqlExpressionResult, ISqlExpressionProxy
    {
        private ISqlExpressionResult _result;
        public SqlExpressionMaskResult(ISqlExpression mask, ISqlExpressionResult result):
            base(mask)
        {
            _result = result;
        }

        public object? Result()
        {
            return _result.Result();
        }

        public void Accept(object? value)
        {
            _result.Accept(value);
        }

        public bool TryGet(string key, out object? value)
        {
            return _result.TryGet(key, out value);
        }
    }
    public interface ISqlExpressionResultList : IEnumerable<ISqlExpressionResult>
    {
        ISqlExpressionResult Add(ISqlExpression expression, params string[] keys);
        static ISqlExpressionResultList Default() => new SqlExpressionResultList();
        static ISqlExpressionResultList Empty() => SqlExpressionEmptyResultList.Instance;
    }
    public interface ISqlExpressionResult : ISqlExpressionProxy
    {
        bool TryGet(string key,out object? value);
        object? Result();
        void Accept(object? value);
    }
    public static class ISqlExpressionResultExtensions
    {
        public static ISqlExpressionResult Mask(this ISqlExpressionResult result, ISqlExpression mask)
        {
            return new SqlExpressionMaskResult(mask, result);
        }
    }
}
