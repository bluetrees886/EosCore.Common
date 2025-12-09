using System;
using System.Collections.Generic;
using System.Dynamic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EosCore.Common.Data.Trace
{
    using ObjectMemberSet = IDictionary<string, object?>;
    class DynamicSnapshot : Snapshot, IDynamicMetaObjectProvider
    {
        private string _name;
        protected override void doRefresh(ObjectMemberSet members)
        {
            foreach (var member in Dynamic.DynamicInvoker.GetMemberNames(Owner))
            {
                var value = Dynamic.DynamicInvoker.InvokeGetMember(Owner, member);
                members[member] = value;
            }
        }
        protected override void doUpdate(ObjectMemberSet values)
        {
            foreach (var value in values)
            {
                Update(value.Key, value.Value);
            }
        }
        protected override void doUpdate(string key, object? value)
        {
            Dynamic.DynamicInvoker.InvokeSetMember(Owner, key, value);
        }

        public override object GetOwner() => Owner;
        public override Type? GetMemberType(string name)
        {
            return Dynamic.DynamicInvoker.InvokeGetMemberType(Owner, name);
        }


        public dynamic Owner { get; private set; }
        public DynamicSnapshot(string name, dynamic owner) : base()
        {
            _name = name;
            Owner = owner;
            Refresh();
        }
    }
}
