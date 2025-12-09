using System;
using System.Collections.Concurrent;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EosCore.Common.Data.SqlBuilder
{
    public class SqlBuilderFactories
    {
        private ConcurrentDictionary<string, ISqlBuilder> _providers;
        public static SqlBuilderFactories Instance { get; private set; } = new SqlBuilderFactories();
        SqlBuilderFactories()
        {
            Default = Base.StandardBuilder.Instance;
            _providers = new ConcurrentDictionary<string, ISqlBuilder>();
        }
        public ISqlBuilder Get(string providerName)
        {
            if (_providers.TryGetValue(providerName, out ISqlBuilder? builder))
                return builder;
            return Default;
        }
        public void Add(string providerName, ISqlBuilder builder)
        {
            _providers[providerName] = builder;
        }
        public ISqlBuilder Default { get; private set; }
    }
}
