using EosCore.Common.Dynamic;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Linq.Expressions;
using System.Reflection;
using System.Reflection.Metadata;
using System.Security.Cryptography;
using System.Text;
using System.Threading.Tasks;
using System.Xml.Linq;

namespace EosCore.Common.Data
{
    internal interface IDataInstance<T>
    {
        T? Create(string[] keys, object?[] members);
        IEnumerable<T?> Create(string[] keys, IEnumerable<object?[]> membersSet);
    }
    internal class ValueDataInstance<T> : IDataInstance<T>
    {
        private static T? _doCreateValue(object?[] members)
        {
            if (members.Length > 0)
                return (T?)DbHelper.Convert(members[0], typeof(T));
            else
                return default;
        }
        private static IEnumerable<T?> _doCreateValueList(IEnumerable<object?[]> membersSet)
        {
            foreach (var members in membersSet)
            {
                yield return _doCreateValue(members);
            }
        }
        public T? Create(string[] keys, object?[] members)
        {
            return _doCreateValue(members);
        }
        public IEnumerable<T?> Create(string[] keys, IEnumerable<object?[]> membersSet)
        {
            return _doCreateValueList(membersSet);
        }
    }
    internal class NullableDataInstance<T> : IDataInstance<T>
    {
        private static Type type;
        private static T? _doCreateValue(object?[] members)
        {
            if (members.Length > 0 && members[0] != null)
                return (T?)DbHelper.Convert(members[0], type);
            else
                return default;
        }
        private static IEnumerable<T?> _doCreateValueList(IEnumerable<object?[]> membersSet)
        {
            foreach (var members in membersSet)
            {
                yield return _doCreateValue(members);
            }
        }
        static NullableDataInstance()
        {
            type = Nullable.GetUnderlyingType(typeof(T))!;
        }
        public T? Create(string[] keys, object?[] members)
        {
            return _doCreateValue(members);
        }
        public IEnumerable<T?> Create(string[] keys, IEnumerable<object?[]> membersSet)
        {
            return _doCreateValueList(membersSet);
        }
    }
    internal class ClassDataInstance<T> : IDataInstance<T>
    {
        class ConstructorParameters
        {
            public ConstructorInfo? Constructor;
            public HashSet<string> ParameterNames;
            public IEnumerable<ParameterInfo> Parameters;
            public int ParameterLength;
            public ConstructorParameters(ConstructorInfo constructor)
            {
                Constructor = constructor;
                Parameters = constructor.GetParameters();
                ParameterNames = new HashSet<string>(Parameters.Select(p => p.Name ?? string.Empty));
                ParameterLength = ParameterNames.Count;
            }
            public ConstructorParameters()
            {
                Constructor = null;
                Parameters = Enumerable.Empty<ParameterInfo>();
                ParameterNames = new HashSet<string>();
                ParameterLength = 0;
            }
            public static ConstructorParameters None { get; } = new ConstructorParameters();
        }
        struct Constructor
        {
            public ConstructorParameters Parameters;
            public Func<object?[], object?[]> ParameterGetter;
            public object?[] GetParameterValues(object?[] members)
            {
                return ParameterGetter(members);
            }
            public Constructor(ConstructorParameters constructorParameters, Func<object?[], object?[]> parameterGetter)
            {
                Parameters = constructorParameters;
                ParameterGetter = parameterGetter;
            }
        }
        private static IEnumerable<ConstructorParameters> _constructorParameters;
        private static IDictionary<string, Action<T, object?>> _setters;
        private static IDictionary<string, Action<T, object?>> _buildSetters()
        {
            var setters = new Dictionary<string, Action<T, object?>>();
            var type = typeof(T);
            foreach (var property in type.GetProperties(BindingFlags.Instance | BindingFlags.Public))
            {
                if (property.CanWrite)
                {
                    var defaultValue = property.PropertyType.Default();
                    setters[property.Name] = (instance, value) =>
                    {
                        if (value == null)
                            property.SetValue(instance, defaultValue);
                        else
                            property.SetValue(instance, DbHelper.Convert(value, property.PropertyType));
                    };
                }
            }
            foreach (var field in type.GetFields(BindingFlags.Instance | BindingFlags.Public))
            {
                var defaultValue = field.FieldType.Default();
                setters[field.Name] = (instance, value) =>
                {
                    if (value == null)
                        field.SetValue(instance, defaultValue);
                    else
                        field.SetValue(instance, DbHelper.Convert(value, field.FieldType));
                };
            }
            return setters;
        }
        private static void _setMember(T instance, string name, object? value)
        {
            if (_setters.TryGetValue(name, out Action<T, object?>? action))
            {
                action(instance, value);
            }
        }
        private static int _getParameterPos(string[] names, string? name)
        {
            for (var i = 0; i < names.Length; i++)
            {
                if (names[i] == name)
                    return i;
            }
            return -1;
        }
        private static Constructor _getConstructorParameters(string[] names)
        {
            foreach (var cp in _constructorParameters)
            {
                if (cp.ParameterLength <= names.Length)
                {
                    int count = 0;
                    for (var i = 0; i < names.Length; i++)
                    {
                        var name = names[i];
                        if (cp.ParameterNames.Contains(name))
                        {
                            count++;
                        }
                    }
                    var poslist = new int[cp.ParameterLength];
                    if (count == cp.ParameterLength)
                    {
                        int idx1 = 0;
                        foreach (var p in cp.Parameters)
                        {
                            var pos = _getParameterPos(names, p.Name);
                            poslist[idx1++] = pos;
                        }
                    }
                    else
                    {
                        int idx1 = 0;
                        foreach (var p in cp.Parameters)
                        {
                            poslist[idx1] = idx1;
                            idx1++;
                        }
                    }
                    Func<object?[], object?[]> pg2 = (members) =>
                    {
                        var ret = new object?[cp.ParameterLength];
                        for (var i = 0; i < cp.ParameterLength; i++)
                        {
                            ret[i] = members[poslist[i]];
                        }
                        return ret;
                    };
                    return new Constructor(cp, pg2);
                }
            }
            return new Constructor(ConstructorParameters.None, (_) => new object?[0]);
            throw new NotImplementedException($"cann't create type {typeof(T)} instance with members ({string.Join(",", names)})");
        }
        private static T _doCreate(Constructor constructor, string[] keys, object?[] members)
        {
            var ins = (T)Activator.CreateInstance(typeof(T), constructor.GetParameterValues(members))!;
            if (keys.Length > constructor.Parameters.ParameterLength)
            {
                for (var i = 0; i < keys.Length; i++)
                {
                    var key = keys[i];
                    if (!constructor.Parameters.ParameterNames.Contains(key))
                        _setMember(ins, key, members[i]);
                }
            }
            return ins;
        }
        private static IEnumerable<T> _doCreateList(Constructor constructor, string[] keys, IEnumerable<object?[]> membersSet)
        {
            foreach (var members in membersSet)
            {
                yield return _doCreate(constructor, keys, members);
            }
        }
        static ClassDataInstance()
        {
            var type = typeof(T);
            var constructors = type.GetConstructors();
            _constructorParameters = constructors.Select(c => new ConstructorParameters(c)).OrderByDescending(cp => cp.ParameterLength).ToArray();
            _setters = _buildSetters();
        }
        public T Create(string[] keys, object?[] members)
        {
            var constructor = _getConstructorParameters(keys);
            return _doCreate(constructor, keys, members);
        }
        public IEnumerable<T> Create(string[] keys, IEnumerable<object?[]> membersSet)
        {
            var constructor = _getConstructorParameters(keys);
            return _doCreateList(constructor, keys, membersSet);
        }
    }
    internal static class DataInstance<T>
    {
        private static IDataInstance<T> _dataInstance;
        static DataInstance()
        {
            if (typeof(T).IsGenericType && typeof(T).GetGenericTypeDefinition() == typeof(Nullable<>))
                _dataInstance = new NullableDataInstance<T>();
            else if (typeof(T).IsValueType)
                _dataInstance = new ValueDataInstance<T>();
            else if (typeof(T) == typeof(string))
                _dataInstance = new ValueDataInstance<T>();
            else
                _dataInstance = new ClassDataInstance<T>();
        }
        public static T? Create(string[] keys, object?[] members)
        {
            return _dataInstance.Create(keys, members);
        }
        public static IEnumerable<T?> Create(string[] keys, IEnumerable<object?[]> membersSet)
        {
            return _dataInstance.Create(keys, membersSet);
        }
    }
}
