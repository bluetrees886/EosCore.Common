using System;
using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EosCore.Common.Settings
{
    public interface IObjectSettings
    {
        IEnumerable<string> Keys { get; }
        bool Exists(string key);
        object? Get(string key, bool throwException = false, object? defaultValue = default);
        bool TryGet(string key, [NotNullWhen(true)]out object? value);
    }
    public interface IObjectSettings<[DynamicallyAccessedMembers(DynamicallyAccessedMemberTypes.PublicParameterlessConstructor)] out T> : IObjectSettings
        where T : class
    {
        T Value { get; }
    }
}
