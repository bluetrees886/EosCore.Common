using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EosCore.Common.Data.SqlBuilder.Expressions
{
    public class ListExpression<T> : EnumerableExpression<T>, IList<T>, ICollection<T>, IList, ICollection, IReadOnlyList<T>, IReadOnlyCollection<T>
        where T : ISqlExpression
    {
        private List<T> _items;
        public override IEnumerable<T> Expressions => _items;
        public ListExpression() : base()
        {
            _items = new List<T>();
        }
        public ListExpression(IEnumerable<T> collection) : base()
        {
            _items = new List<T>(collection);
        }
        public override bool IsEmpty => !_items.Any(t => !t.IsNullOrEmpty());
        public virtual void AddRange(IEnumerable<T> collection)
        {
            _items.AddRange(collection);
        }
        public virtual T this[int index] { get => ((IList<T>)_items)[index]; set => ((IList<T>)_items)[index] = value; }
        object? IList.this[int index] { get => ((IList)_items)[index]; set => ((IList)_items)[index] = value; }

        public virtual int Count => ((ICollection<T>)_items).Count;

        public virtual bool IsReadOnly => ((ICollection<T>)_items).IsReadOnly;

        public virtual bool IsFixedSize => ((IList)_items).IsFixedSize;

        public virtual object SyncRoot => ((ICollection)_items).SyncRoot;

        public virtual bool IsSynchronized => ((ICollection)_items).IsSynchronized;

        public virtual void Add(T item)
        {
            ((ICollection<T>)_items).Add(item);
        }

        public virtual int Add(object? value)
        {
            return ((IList)_items).Add(value);
        }

        public virtual void Clear()
        {
            ((ICollection<T>)_items).Clear();
        }

        public virtual bool Contains(T item)
        {
            return ((ICollection<T>)_items).Contains(item);
        }

        public virtual bool Contains(object? value)
        {
            return ((IList)_items).Contains(value);
        }

        public virtual void CopyTo(T[] array, int arrayIndex)
        {
            ((ICollection<T>)_items).CopyTo(array, arrayIndex);
        }

        public virtual void CopyTo(Array array, int index)
        {
            ((ICollection)_items).CopyTo(array, index);
        }

        public virtual int IndexOf(T item)
        {
            return ((IList<T>)_items).IndexOf(item);
        }

        public virtual int IndexOf(object? value)
        {
            return ((IList)_items).IndexOf(value);
        }

        public virtual void Insert(int index, T item)
        {
            ((IList<T>)_items).Insert(index, item);
        }

        public virtual void Insert(int index, object? value)
        {
            ((IList)_items).Insert(index, value);
        }

        public virtual bool Remove(T item)
        {
            return ((ICollection<T>)_items).Remove(item);
        }

        public virtual void Remove(object? value)
        {
            ((IList)_items).Remove(value);
        }

        public virtual void RemoveAt(int index)
        {
            ((IList<T>)_items).RemoveAt(index);
        }
    }
}
