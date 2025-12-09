using System;
using System.Collections.Concurrent;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading;
using System.Threading.Tasks;

namespace EosCore.Common.App
{
    public static class CallContext
    {
        class AsyncLocalAccessor<T>
        {
            public T? Value { get; set; }
            public AsyncLocalAccessor() { }
            public AsyncLocalAccessor(T value)
            {
                Value = value;
            }
        }
        private static AsyncLocal<AsyncLocalAccessor<object?>> _hostContext;
        private static ConcurrentDictionary<string, AsyncLocal<object?>> _items;

        static CallContext()
        {
            _hostContext = new AsyncLocal<AsyncLocalAccessor<object?>>();
            _items = new ConcurrentDictionary<string, AsyncLocal<object?>>();
        }
        public static void SetData(string name, object? data) =>
           _items.GetOrAdd(name, _ => new AsyncLocal<object?>()).Value = data;

        public static object? GetData(string name) =>
            _items.TryGetValue(name, out AsyncLocal<object?>? data) ? data?.Value : default;
        public static void FreeNamedDataSlot(string name) => _items.Remove(name, out _);
        public static object? HostContext
        {
            get => _hostContext.Value?.Value; 
            set
            {
                if (_hostContext.Value == null) 
                    _hostContext.Value = new AsyncLocalAccessor<object?>(value); 
                else 
                    _hostContext.Value.Value = value;
            }
        }
    }
    
}
