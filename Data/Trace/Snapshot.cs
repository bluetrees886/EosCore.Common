using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;
using System.Dynamic;
using System.Linq;
using System.Linq.Expressions;
using System.Text;
using System.Threading.Tasks;

namespace EosCore.Common.Data.Trace
{
    using ObjectMemberSet = IDictionary<string, object?>;
    public abstract class Snapshot : IDynamicMetaObjectProvider, ObjectMemberSet
    {
        ExpandoObject _snapshot;
        protected ObjectMemberSet oriMembers;
        protected ObjectMemberSet chgMembers;
        protected ObjectMemberSet curMembers;
        protected ObjectMemberSet tmpMembers;
        protected virtual bool notEquals(object? value1, object? value2)
        {
            //此处为object装箱后的比较，需要使用Equals比较原始值
            return value1 != value2 &&
                (value1 == null || value2 == null || !value1.Equals(value2));
        }

        public abstract object GetOwner();
        public abstract Type? GetMemberType(string name);

        public ICollection<string> Keys => curMembers.Keys;

        public ICollection<object?> Values => curMembers.Values;

        public int Count => curMembers.Count;

        public bool IsReadOnly => curMembers.IsReadOnly;

        public object? this[string key]
        {
            get => curMembers[key]; 
            set
            {
                chgMembers[key] = value;
                curMembers[key] = value;
            }
        }

        protected abstract void doUpdate(string key, object? value);
        protected abstract void doUpdate(ObjectMemberSet values);
        protected abstract void doRefresh(ObjectMemberSet members);
        protected virtual void doMerge(ObjectMemberSet members, ObjectMemberSet items)
        {
            foreach(var k in items.Keys)
            {
                members[k] = items[k];
            }
        }
        protected virtual object? doGetValue(ObjectMemberSet members, string name)
        {
            if(members.TryGetValue(name, out var value))
                return value;
            return default;
        }
        public virtual void Refresh()
        {
            oriMembers.Clear();
            curMembers.Clear();
            //need clear changes becase of trace item use refresh to reset after savechanges
            chgMembers.Clear();
            doRefresh(oriMembers);
            doMerge(curMembers, oriMembers);
        }
        public virtual void Update(ObjectMemberSet values)
        {
            doUpdate(values);
        }
        public virtual void Update(string key, object? value)
        {
            doUpdate(key, value);
        }
        public virtual DynamicMetaObject GetMetaObject(Expression parameter)
        {
            return ((IDynamicMetaObjectProvider)_snapshot).GetMetaObject(parameter);
        }
        public Difference GetDifference()
        {
            tmpMembers.Clear();
            doRefresh(tmpMembers);
            doMerge(tmpMembers, chgMembers);
            var removes = oriMembers.Keys.Except(curMembers.Keys)
                            .Select(k => new DifferenceTerm() { Name = k, NewValue = null, OldValue = oriMembers[k] }).ToArray();
            var inserts = tmpMembers.Keys.Except(oriMembers.Keys)
                            .Select(k => new DifferenceTerm() { Name = k, NewValue = tmpMembers[k], OldValue = null }).ToArray();
            var changes = oriMembers.Keys.Intersect(tmpMembers.Keys)
                            .Select(k => new DifferenceTerm() { Name = k, NewValue = tmpMembers[k], OldValue = oriMembers[k] })
                            .Where(d => notEquals(d.NewValue, d.OldValue)).ToArray();
            return new Difference(
                this,
                changes,
                inserts,
                removes);
        }
        public Difference GetCurrent()
        {
            tmpMembers.Clear();
            doRefresh(tmpMembers);
            doMerge(tmpMembers, chgMembers);
            return new Difference(
            this,
                tmpMembers.Keys.Select(k => new DifferenceTerm()
                {
                    Name = k,
                    NewValue = tmpMembers[k],
                    OldValue = oriMembers.TryGetValue(k, out object? v) ? v : null
                }),
                Enumerable.Empty<DifferenceTerm>(),
                Enumerable.Empty<DifferenceTerm>());
        }

        public void Add(string key, object? value)
        {
            chgMembers.Add(key, value);
            curMembers.Add(key, value);
        }

        public bool ContainsKey(string key)
        {
            return curMembers.ContainsKey(key);
        }

        public bool Remove(string key)
        {
            chgMembers.Remove(key);
            return curMembers.Remove(key);
        }

        public bool TryGetValue(string key, [MaybeNullWhen(false)] out object? value)
        {
            return curMembers.TryGetValue(key, out value);
        }

        public void Add(KeyValuePair<string, object?> item)
        {
            chgMembers.Add(item);
            curMembers.Add(item);
        }

        public void Clear()
        {
            chgMembers.Clear();
            curMembers.Clear();
        }

        public bool Contains(KeyValuePair<string, object?> item)
        {
            return curMembers.Contains(item);
        }

        public void CopyTo(KeyValuePair<string, object?>[] array, int arrayIndex)
        {
            curMembers.CopyTo(array, arrayIndex);
        }

        public bool Remove(KeyValuePair<string, object?> item)
        {
            chgMembers.Remove(item);
            return curMembers.Remove(item);
        }

        public IEnumerator<KeyValuePair<string, object?>> GetEnumerator()
        {
            return curMembers.GetEnumerator();
        }

        IEnumerator IEnumerable.GetEnumerator()
        {
            return ((IEnumerable)curMembers).GetEnumerator();
        }

        public Snapshot()
        {
            _snapshot = new ExpandoObject();
            curMembers = _snapshot;
            oriMembers = new Dictionary<string, object?>();
            chgMembers = new Dictionary<string, object?>();
            tmpMembers = new Dictionary<string, object?>();
        }
    }
}

