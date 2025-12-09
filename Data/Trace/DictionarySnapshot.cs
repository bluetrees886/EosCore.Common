using Microsoft.VisualBasic;
using System;
using System.Collections.Generic;
using System.Dynamic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EosCore.Common.Data.Trace
{
    using ObjectMemberSet = IDictionary<string, object?>;
    class DictionarySnapshot : Snapshot, IDynamicMetaObjectProvider
    {
        private string _name;
        protected override void doRefresh(ObjectMemberSet members)
        {
            foreach (var member in Owner.Keys)
            {
                var value = Owner[member];
                members[member] = value;
            }
        }

        public override object GetOwner() => Owner;
        public override Type? GetMemberType(string name)
        {
            if (Owner.TryGetValue(name, out object? value))
                return value?.GetType();
            return default;
        }

        protected override void doUpdate(ObjectMemberSet values)
        {
            foreach(var value in values)
            {
                Update(value.Key, value.Value);
            }
        }
        protected override void doUpdate(string key, object? value)
        {
            Owner[key] = value;
        }

        public ObjectMemberSet Owner { get; private set; }
        public DictionarySnapshot(string name, ObjectMemberSet owner) : base()
        {
            _name = name;
            Owner = owner;
            Refresh();
        }
    }
}
