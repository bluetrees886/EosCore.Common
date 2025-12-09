using System;
using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EosCore.Common.Data.Mapping
{
    public class CustomeDataMapping : IDataMapping
    {
        private IDictionary<string, IEntityMapping> _mapping;
        public bool TryGetEntity(Type type, [MaybeNullWhen(false)] out IEntityMapping entityMapping)
        {
            return TryGetEntity(type.Name, out entityMapping);
        }
        public bool TryGetEntity(string name, [MaybeNullWhen(false)] out IEntityMapping entityMapping)
        {
            return _mapping.TryGetValue(name, out entityMapping);
        }
        public CustomeDataMapping(IDictionary<string, IEntityMapping> items)
        {
            _mapping = new Dictionary<string, IEntityMapping>(items);
        }
        public CustomeDataMapping(params IEntityMapping[] items) 
            : this(items.ToDictionary(it => it.DataName))
        {

        }
        public CustomeDataMapping(params KeyValuePair<string, IEntityMapping>[] items)
            : this(items.ToDictionary(it => it.Key, items => items.Value))
        {

        }
        public CustomeDataMapping Set(string name, IEntityMapping entityMapping)
        {
            _mapping[name] = entityMapping;
            return this;
        }
        public CustomeDataMapping Remove(string name)
        {
            _mapping.Remove(name);
            return this;
        }
    }
}
