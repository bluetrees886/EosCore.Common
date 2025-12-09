using System;
using System.Collections;
using System.Collections.Generic;
using System.Dynamic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EosCore.Common.Data
{
    using ObjectMemberSet = IDictionary<string, object?>;
    [Serializable]
    public class DynamicEntity : System.Dynamic.DynamicObject, ObjectMemberSet
    {
        private Dictionary<string, object?> _map = new Dictionary<string, object?>();

        public object? this[string key] { get => ((ObjectMemberSet)_map)[key]; set => ((ObjectMemberSet)_map)[key] = value; }

        public ICollection<string> Keys => ((ObjectMemberSet)_map).Keys;

        public ICollection<object?> Values => ((ObjectMemberSet)_map).Values;

        public int Count => ((ObjectMemberSet)_map).Count;

        public bool IsReadOnly => ((ObjectMemberSet)_map).IsReadOnly;

        public void Add(string key, object? value)
        {
            ((ObjectMemberSet)_map).Add(key, value);
        }

        public void Add(KeyValuePair<string, object?> item)
        {
            ((ObjectMemberSet)_map).Add(item);
        }

        public void Clear()
        {
            ((ObjectMemberSet)_map).Clear();
        }

        public bool Contains(KeyValuePair<string, object?> item)
        {
            return ((ObjectMemberSet)_map).Contains(item);
        }

        public bool ContainsKey(string key)
        {
            return ((ObjectMemberSet)_map).ContainsKey(key);
        }

        public void CopyTo(KeyValuePair<string, object?>[] array, int arrayIndex)
        {
            ((ObjectMemberSet)_map).CopyTo(array, arrayIndex);
        }

        public IEnumerator<KeyValuePair<string, object?>> GetEnumerator()
        {
            return ((ObjectMemberSet)_map).GetEnumerator();
        }

        public bool Remove(string key)
        {
            return ((ObjectMemberSet)_map).Remove(key);
        }

        public bool Remove(KeyValuePair<string, object?> item)
        {
            return ((ObjectMemberSet)_map).Remove(item);
        }

        public bool TryGetValue(string key, out object? value)
        {
            return ((ObjectMemberSet)_map).TryGetValue(key, out value);
        }

        IEnumerator IEnumerable.GetEnumerator()
        {
            return ((ObjectMemberSet)_map).GetEnumerator();
        }
        public override IEnumerable<string> GetDynamicMemberNames()
        {
            return _map.Keys;
        }
        public override bool TryDeleteMember(DeleteMemberBinder binder)
        {
            return _map.Remove(binder.Name);
        }
        public override bool TryGetMember(GetMemberBinder binder, out object? result)
        {
            return _map.TryGetValue(binder.Name, out result);
        }
        public override bool TrySetMember(SetMemberBinder binder, object? value)
        {
            _map[binder.Name] = value;
            return true;
        }
    }
}
