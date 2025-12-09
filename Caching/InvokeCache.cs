using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EosCore.Common.Caching
{
    public class InvokeCache<T>
        where T : class
    {
        private ICache _memCacheStore;//= Cache.GetCache(typeof(InvokeCache<T>).AssemblyQualifiedName);

        public T? Get(string key, Func<string, T?> getItem, TimeSpan liveTimeSpan)
        {
            T? retVal = default;
            bool isHadValue = _memCacheStore.Contains(key);
            if (isHadValue)
                retVal = (T?)_memCacheStore.Get(key);
            if (retVal == default)
            {
                retVal = getItem(key);
                if (retVal != default)
                {
                    if (liveTimeSpan != ICache.NoSlidingExpiration)
                        _memCacheStore.Set(key, retVal, DateTimeOffset.Now.Add(liveTimeSpan));
                    else
                        _memCacheStore.Set(key, retVal, ICache.InfiniteAbsoluteExpiration);
                }
            }
            return retVal;
        }
        public T? Get(string key, Func<string, T> getItem, Lazy<TimeSpan> liveTimeSpan)
        {
            T? retVal = default;
            bool isHadValue = _memCacheStore.Contains(key);
            if (isHadValue)
                retVal = (T?)_memCacheStore.Get(key);
            if (retVal == default)
            {
                retVal = getItem(key);
                if (retVal != default)
                {
                    if (liveTimeSpan.Value != ICache.NoSlidingExpiration)
                        _memCacheStore.Set(key, retVal, DateTimeOffset.Now.Add(liveTimeSpan.Value));
                    else
                        _memCacheStore.Set(key, retVal, ICache.InfiniteAbsoluteExpiration);
                }
            }
            return retVal;
        }

        public T? Get(string key, Func<string, T?> getItem)
        {
            return Get(key, getItem, ICache.NoSlidingExpiration);
        }
        public InvokeCache(ICacheBuilder memCacheStore)
        {
            _memCacheStore = memCacheStore.GetCache(typeof(InvokeCache<T>).AssemblyQualifiedName ?? nameof(InvokeCache<T>));
        }
    }
}
