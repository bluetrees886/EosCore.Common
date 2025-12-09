using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EosCore.Common.Caching
{
    public interface ICache
    {
        public static readonly DateTimeOffset InfiniteAbsoluteExpiration = DateTimeOffset.MaxValue;

        public static readonly TimeSpan NoSlidingExpiration = TimeSpan.Zero;
        //long CatchItemCount { get; }
        bool Contains(string key);
        void Set(string key, object data);
        void Set(string key, object data, DateTimeOffset expTime);
        void Set(string key, object data, TimeSpan slidingExpireTimeSpan);
        void Set(string key, object data, DateTimeOffset expTime, TimeSpan slidingExpireTimeSpan);
        object? Get(string key);
        void Remove(string key);
        //void Clear();
    }
}
