using EosCore.Common.Data.Linq;
using EosCore.Common.Data.Mapping;
using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;
using System.Dynamic;
using System.IO;
using System.Linq;
using System.Linq.Expressions;
using System.Reflection;
using System.Text;
using System.Threading.Channels;
using System.Threading.Tasks;

namespace EosCore.Common.Data.Trace
{
    using ObjectMemberSet = IDictionary<string, object?>;
    /// <summary>
    /// 生成一组对象快照，跟踪对象属性变化
    /// </summary>
    public class TraceContext : IEnumerable<ITraceItem>
    {
        private Dictionary<object, ITraceItem> _map;
        private IEnumerable<ITraceItem> _items => _map.Values;
        private IEnumerable<object> _keys => _map.Keys;

        public TraceContext() : this(null)
        {
        }
        public TraceContext(IDataMapping? dataMapping)
        {
            _map = new Dictionary<object, ITraceItem>();
            DataMapping = new RuntimeDataMapping(dataMapping);
        }
        public IDataMapping DataMapping
        {
            get;
            set;
        }
        /// <summary>
        /// 刷新当前上下文中所有的实体对象到最新状态，不改变他们的状态
        /// </summary>
        public void Refresh()
        {
            foreach (var item in _items)
                item.Reset();
        }
        /// <summary>
        /// 刷新当前上下文中所有的实体对象到最新状态，并变更他们的状态为Update
        /// 通常用于提交数据库后变更实体为Update
        /// </summary>
        public void Accept()
        {
            foreach (var item in _items)
                item.Reset(TraceState.Update);
        }
        public void Insert<T>(IEnumerable<T> items)
            where T : class
        {
            foreach (var item in items)
            {
                Attach(item.ForInsert());
            }
        }
        public void Update<T>(IEnumerable<T> items)
            where T : class
        {
            foreach (var item in items)
            {
                Attach(item.ForUpdate());
            }
        }
        public void Insert(string name, IEnumerable<ObjectMemberSet> items)
        {
            foreach (var item in items)
            {
                Attach(item.ForInsert(name));
            }
        }
        public void Update(string name, IEnumerable<ObjectMemberSet> items)
        {
            foreach (var item in items)
            {
                Attach(item.ForUpdate(name));
            }
        }
        public void DynamicInsert(string name, IEnumerable<object> items)
        {
            foreach (var item in items)
            {
                Attach(item.DynamicForInsert(name));
            }
        }
        public void DynamicUpdate(string name, IEnumerable<object> items)
        {
            foreach (var item in items)
            {
                Attach(item.DynamicForUpdate(name));
            }
        }
        public ITraceItem Insert<T>(T item)
            where T : class
        {
            return Attach(item.ForInsert());
        }
        public ITraceItem Update<T>(T item)
            where T : class
        {
            return Attach(item.ForUpdate());
        }
        public ITraceItem Insert(string name, ObjectMemberSet item)
        {
            return Attach(item.ForInsert(name));
        }
        public ITraceItem Update(string name, ObjectMemberSet item)
        {
            return Attach(item.ForUpdate(name));
        }
        public ITraceItem DynamicInsert(string name, object item)
        {
            return Attach(item.DynamicForInsert(name));
        }
        public ITraceItem DynamicUpdate(string name, object item)
        {
            return Attach(item.DynamicForUpdate(name));
        }
        public ITraceItem Attach(ITraceItem traceItem)
        {
            object owner = traceItem.Target.GetOwner();
            //如已经存在相同对象的快照，则继承原有对象的快照，以便保证可以更新
            if(_map.TryGetValue(owner, out var oriTraceItem))
            {
                traceItem.Accept(oriTraceItem);
            }
            _map[owner] = traceItem;
            return traceItem;
        }
        public ITraceItem Attach(ITraceItem traceItem, bool replace)
        {
            if (replace)
            {
                object owner = traceItem.Target.GetOwner();
                _map[owner] = traceItem;
                return traceItem;
            }
            return Attach(traceItem);
        }
        public void Attach(IEnumerable<ITraceItem> items)
        {
            foreach (var item in items)
            {
                Attach(item);
            }
        }
        public void Attach(IEnumerable<ITraceItem> items, bool replace)
        {
            foreach (var item in items)
            {
                Attach(item, replace);
            }
        }
        public void Detach<T>(T item)
            where T : class
        {
            _map.Remove(item);
        }
        public void Detach(Dictionary<string, object?> item)
        {
            _map.Remove(item);
        }
        public void Detach(dynamic item)
        {
            _map.Remove(item);
        }
        public IEnumerator<ITraceItem> GetEnumerator()
        {
            return _items.GetEnumerator();
        }
        IEnumerator IEnumerable.GetEnumerator()
        {
            return ((IEnumerable)_items).GetEnumerator();
        }
        public IEnumerable<object> Keys => _keys;
    }
}
