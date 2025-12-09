using EosCore.Common.Dynamic;
using System;
using System.Buffers;
using System.Collections.Concurrent;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Text;
using System.Threading;
using System.Threading.Tasks;

namespace EosCore.Common.Caching
{
    class DefaultCache : ICache
    {
        private ConcurrentDictionary<string, CacheEntry> _entries;
        private ICollection<KeyValuePair<string, CacheEntry>> _entriesCollection => _entries;
        private DateTimeOffset _lastExpirationScan;
        private TimeSpan _expirationScanFrequency = TimeSpan.FromSeconds(10);
        private void _removeEntry(KeyValuePair<string, CacheEntry> item)
        {
            _entriesCollection.Remove(item);
            //if (_entriesCollection.Remove(item))
            //{
            //    if (_options.SizeLimit.HasValue)
            //    {
            //        Interlocked.Add(ref _cacheSize, -entry.Size.Value);
            //    }
            //    entry.InvokeEvictionCallbacks();
            //}
        }
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        private void _scanExpiredItemsIfNeeded(DateTimeOffset utcNow)
        {
            if (_expirationScanFrequency < utcNow - _lastExpirationScan)
            {
                ScheduleTask(utcNow);
            }

            void ScheduleTask(DateTimeOffset utcNow)
            {
                _lastExpirationScan = utcNow;
                Task.Factory.StartNew(state => _scanExpiredItems((DefaultCache)state!), this,
                    CancellationToken.None, TaskCreationOptions.DenyChildAttach, TaskScheduler.Default);
            }
        }

        private static void _scanExpiredItems(DefaultCache cache)
        {
            foreach (KeyValuePair<string, CacheEntry> item in cache._entries)
            {
                CacheEntry entry = item.Value;
                if (entry.CheckExpired(cache._lastExpirationScan))
                    cache._removeEntry(item);
            }
        }
        public string Name { get; private set; }
        public DefaultCache(string name)
        {
            Name = name;
            _entries = new ConcurrentDictionary<string, CacheEntry>();
        }
        //public IEnumerable<string> Keys => _entries.Keys;

        public long CatchItemCount => _entries.Count;

        //public void Clear()
        //{
        //    _entries.Clear();
        //}

        public bool Contains(string key)
        {
            return _entries.ContainsKey(key);
        }

        public object? Get(string key)
        {
            _scanExpiredItemsIfNeeded(DateTimeOffset.Now);
            if (_entries.TryGetValue(key, out CacheEntry? entry))
            {
                return entry?.GetValue();
            }
            return default;
        }

        public void Remove(string key)
        {
            _entries.TryRemove(key, out _);
            _scanExpiredItemsIfNeeded(DateTimeOffset.Now);
        }

        //public void Clear()
        //{
        //    _entries.Clear();
        //    _scanExpiredItemsIfNeeded(DateTimeOffset.Now);
        //}

        public void Set(string key, object data)
        {
            _entries.AddOrUpdate(key, (key) => new CacheEntry(data), (key, source) => source.Reset(data));
        }

        public void Set(string key, object data, DateTimeOffset expTime)
        {
            _entries.AddOrUpdate(key, (key) => new CacheEntry(data, expTime), (key, source) => source.Reset(data, expTime));
        }

        public void Set(string key, object data, TimeSpan expireTimeSpan)
        {
            _entries.AddOrUpdate(key, (key) => new CacheEntry(data, expireTimeSpan), (key, source) => source.Reset(data, expireTimeSpan));
        }

        public void Set(string key, object data, DateTimeOffset expTime, TimeSpan expireTimeSpan)
        {
            _entries.AddOrUpdate(key, (key) => new CacheEntry(data, expTime, expireTimeSpan), (key, source) => source.Reset(data, expTime, expireTimeSpan));
        }
    }
    class CacheEntry
    {
        private object? _value;
        public bool CheckExpired(DateTimeOffset now)
        {
            if (_value == null)
                return true;

            if (now < ExpireTime && (SlidingExpireTime == ICache.NoSlidingExpiration || (now - LastVisitTime) < SlidingExpireTime))
            {
                LastVisitTime = now;
                return false;
            }
            else
            {
                _value = default;
                return true;
            }
        }
        public object? GetValue()
        {
            CheckExpired(DateTimeOffset.Now);
            return _value;
        }
        public DateTimeOffset CreateTime;
        public DateTimeOffset LastVisitTime;
        public DateTimeOffset ExpireTime;
        public TimeSpan SlidingExpireTime;
        public CacheEntry Reset(object? value)
        {
            return Reset(value, ICache.InfiniteAbsoluteExpiration, ICache.NoSlidingExpiration);
        }
        public CacheEntry Reset(object? value, TimeSpan slidingExpireTime)
        {
            return Reset(value, ICache.InfiniteAbsoluteExpiration, slidingExpireTime);
        }
        public CacheEntry Reset(object? value, DateTimeOffset expireTime)
        {
            return Reset(value, expireTime, ICache.NoSlidingExpiration);
        }
        public CacheEntry Reset(object? value, DateTimeOffset expireTime, TimeSpan slidingExpireTime)
        {
            _value = value;
            var now = DateTimeOffset.Now;
            CreateTime = now;
            LastVisitTime = now;
            ExpireTime = expireTime;
            SlidingExpireTime = slidingExpireTime;
            return this;
        }
        public CacheEntry(object? value, TimeSpan slidingExpireTime) : this(value, ICache.InfiniteAbsoluteExpiration, slidingExpireTime)
        {
        }
        public CacheEntry(object? value, DateTimeOffset expireTime) : this(value, expireTime, ICache.NoSlidingExpiration)
        {
        }
        public CacheEntry(object? value) : this(value, ICache.InfiniteAbsoluteExpiration, ICache.NoSlidingExpiration)
        {
        }
        public CacheEntry(object? value, DateTimeOffset expireTime, TimeSpan slidingExpireTime)
        {
            _value = value;
            var now = DateTimeOffset.Now;
            CreateTime = now;
            LastVisitTime = now;
            ExpireTime = expireTime;
            SlidingExpireTime = slidingExpireTime;
        }
    }
}
