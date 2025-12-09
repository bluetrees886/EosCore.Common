using System;
using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EosCore.Common.Data.Mapping
{
    public interface IDataMapping
    {
        IEntityMapping GetEntity<T>()
        {
            return GetEntity(typeof(T));
        }
        IEntityMapping GetEntity(Type type)
        {
            if (TryGetEntity(type, out var entity))
                return entity;
            throw new NotSupportedException($"Type {type.FullName} hasn't mapping entity");
        }
        IEntityMapping GetEntity(string name)
        {
            if(TryGetEntity(name, out var entity))
                return entity;
            throw new NotSupportedException($"Name {name} hasn't mapping entity");
        }
        bool TryGetEntity(Type type, [MaybeNullWhen(false)] out IEntityMapping entityMapping);
        bool TryGetEntity(string name, [MaybeNullWhen(false)] out IEntityMapping entityMapping);
    }
}
