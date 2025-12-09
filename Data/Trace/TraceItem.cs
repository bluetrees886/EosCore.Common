using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EosCore.Common.Data.Trace
{
    using ObjectMemberSet = IDictionary<string, object?>;
    public class TraceItem : ITraceItem
    {
        private IEnumerable<ITraceItem> _links;
        private Snapshot _target;
        private string _name;
        private TraceState _prevState;
        private TraceState _state;
        public virtual string Name { get => _name; }
        public TraceItem(string name, Snapshot target, TraceState state)
        {
            _name = name;
            _state = state;
            _prevState = state;
            _target = target;
            _links = Enumerable.Empty<ITraceItem>();
        }
        public virtual TraceState State => _state;

        public virtual Snapshot Target => _target;

        public virtual IEnumerable<ITraceItem> Links => _links;

        public virtual void AddLink(ITraceItem item)
        {
            _links = _links.Append(item);
        }
        public virtual void AddLinks(params ITraceItem[] items)
        {
            _links = _links.Concat(items);
        }

        public virtual TraceState Off()
        {
            if (_state != TraceState.None)
            {
                _prevState = _state;
                _state = TraceState.None;
                return _prevState;
            }
            return _state;
        }

        public virtual void On(TraceState state)
        {
            if (state != TraceState.None && _state != state)
            {
                _prevState = _state;
                _state = state;
            }
        }
        public virtual void On()
        {
            if (_state == TraceState.None)
                _state = _prevState;
        }

        public virtual void Reset(TraceState state)
        {
            _state = state;
            _prevState = state;
            Target.Refresh();
            foreach (var link in _links)
                link.Reset(state);
        }
        public virtual void Reset()
        {
            Target.Refresh();
            foreach (var link in _links)
                link.Reset();
        }

        public void Accept(ITraceItem source)
        {
            _target = source.Target;
        }
    }
    internal class TraceItem<T> : TraceItem, ITraceItem
        where T : class
    {
        private T _source;
        public TraceItem(T item, TraceState state) 
            : base(typeof(T).Name, new ObjectSnapshot<T>(item), state)
        {
            _source = item;
        }

        public T Source => _source;
    }
    internal class DynamicTraceItem : TraceItem, ITraceItem
    {
        private dynamic _source;
        public DynamicTraceItem(string name, dynamic item, TraceState state) 
            : base(name, new DynamicSnapshot(name, item), state)
        {
            _source = item;
        }
        public dynamic Source => _source;
    }
    internal class DictionaryTraceItem : TraceItem, ITraceItem
    {
        private ObjectMemberSet _source;
        public DictionaryTraceItem(string name, ObjectMemberSet item, TraceState state)
            : base(name, new DictionarySnapshot(name, item), state)
        {
            _source = item;
        }

        public ObjectMemberSet Source => _source;
    }
    public interface ITraceItem
    {
        /// <summary>
        /// 名称
        /// </summary>
        string Name { get; }
        /// <summary>
        /// 跟踪状态
        /// </summary>
        TraceState State { get; }
        /// <summary>
        /// 实体快照
        /// </summary>
        Snapshot Target { get; }
        IEnumerable<ITraceItem> Links { get; }
        /// <summary>
        /// 更新关联实体并重置状态为指定跟踪状态
        /// </summary>
        /// <param name="state">跟踪状态</param>
        void Reset(TraceState state);
        /// <summary>
        /// 仅仅更新关联实体不重置状态为指定跟踪状态
        /// </summary>
        void Reset();
        /// <summary>
        /// 暂时挂起更新或插入，使用<seealso cref="On()"/>或<seealso cref="On(TraceState)"/>还原或重置为更新或插入
        /// </summary>
        /// <returns></returns>
        TraceState Off();
        /// <summary>
        /// 重新更新或插入或变更插入为更新或变更更新为插入
        /// </summary>
        /// <param name="state">跟踪状态</param>
        void On(TraceState state);
        /// <summary>
        /// 还原挂起前的跟踪状态，<seealso cref="Off"/>
        /// </summary>
        void On();
        /// <summary>
        /// 添加管理的子项（实体）
        /// </summary>
        /// <param name="item"></param>
        void AddLink(ITraceItem item);
        /// <summary>
        /// 添加管理的子项（实体）集合
        /// 这里使用数组，强制具体化集合。
        /// </summary>
        /// <param name="items"></param>
        void AddLinks(params ITraceItem[] items);
        /// <summary>
        /// 从另一个跟踪项接受快照
        /// </summary>
        /// <param name="source"></param>
        void Accept(ITraceItem source);
    }
    public enum TraceState
    {
        None = 0,
        Insert = 1,
        Update = 2
    }
}
