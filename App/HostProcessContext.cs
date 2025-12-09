using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EosCore.Common.App
{
    internal class HostProcessContext : IProcessContext
    {
        private IDictionary<object, object?> _items = new Dictionary<object, object?>();
        public HostProcessContext()
        {
            _processRequest = new HostProcessRequest(this);
            _processResponse = new HostProcessResponse(this);
        }
        internal dynamic? context
        {
            get
            {
                return CallContext.HostContext;
            }
        }
        private IProcessRequest _processRequest;
        private IProcessResponse _processResponse;
        public IProcessRequest Request { get => _processRequest; }
        public IProcessResponse Response { get => _processResponse; }
        public IDictionary<object, object?> Items
        {
            get => context?.Items ?? _items;
        }

        public ISubscriptionToken? AddOnRequestCompleted(Action<IProcessContext> callback)
        {
            if (context != null)
                return context.AddOnRequestCompleted(callback);
            return default;
        }

        public ISubscriptionToken? DisposeOnPipelineCompleted(IDisposable target)
        {
            if (context != null)
                return context.DisposeOnPipelineCompleted(target);
            return default;
        }

        public DateTime GetApplicationStartTime()
        {
            if (context != null)
                return context.GetApplicationStartTime();
            return default;
        }

        public bool ProcessClientCache(DateTime? lastModifyTime, string etag)
        {
            return default;
        }

        public object? GetCacheItem(string name)
        {
            return default;
        }

        public void SetCacheItem(string name, object value)
        {
        }
    }
}
