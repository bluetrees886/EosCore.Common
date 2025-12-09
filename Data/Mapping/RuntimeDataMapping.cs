using EosCore.Common.Data.SqlBuilder.Expressions;
using System;
using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EosCore.Common.Data.Mapping
{
    internal class RuntimeDataMapping : IDataMapping
    {
        private IDataMapping _mapping;
        public static RuntimeDataMapping Create(IDataMapping? originalMapping)
        {
            if (originalMapping is RuntimeDataMapping mapping)
                return mapping;
            return new RuntimeDataMapping(originalMapping);
        }
        public RuntimeDataMapping(IDataMapping? originalMapping)
        {
            if (originalMapping == null)
                _mapping = ObjectDataMapping.Default;
            else
                _mapping = new LinkedDataMapping(originalMapping, ObjectDataMapping.Default);
        }

        public bool TryGetEntity(Type type, [MaybeNullWhen(false)] out IEntityMapping entityMapping)
            => _mapping.TryGetEntity(type, out entityMapping);

        public bool TryGetEntity(string name, [MaybeNullWhen(false)] out IEntityMapping entityMapping)
            => _mapping.TryGetEntity(name, out entityMapping);
    }
}
