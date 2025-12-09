using EosCore.Common.Logger;
using System;
using System.Collections.Concurrent;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EosCore.Common.Caching
{
    public class DefaultCacheBuilder : ICacheBuilder
    {
        private ConcurrentDictionary<string, ICache> _cacheDic = new ConcurrentDictionary<string, ICache>();
        public ICache GetCache(string name)
        {
            return _cacheDic.GetOrAdd(name, (k) =>
            {
                return new DefaultCache(k);
            });
        }
    }
}
