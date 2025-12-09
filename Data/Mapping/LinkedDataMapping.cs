using System;
using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EosCore.Common.Data.Mapping
{
    internal class LinkedDataMapping : IDataMapping
    {
        private IEnumerable<IDataMapping> _items;
        public LinkedDataMapping(params IDataMapping[] items)
        {
            _items = items;
        }
        public LinkedDataMapping(IEnumerable<IDataMapping> items)
        {
            _items = items;
        }
        public bool TryGetEntity(Type type, [MaybeNullWhen(false)] out IEntityMapping entityMapping)
        {
            foreach (var item in _items)
            {
                if (item.TryGetEntity(type, out entityMapping))
                    return true;
            }
            entityMapping = default;
            return false;
        }

        public bool TryGetEntity(string name, [MaybeNullWhen(false)] out IEntityMapping entityMapping)
        {
            foreach (var item in _items)
            {
                if (item.TryGetEntity(name, out entityMapping))
                    return true;
            }
            entityMapping = default;
            return false;
        }
    }
}
