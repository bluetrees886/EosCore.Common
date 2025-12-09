using System;
using System.Collections.Generic;
using System.Dynamic;
using System.Linq;
using System.Reflection;
using System.Security;
using System.Text;
using System.Threading.Tasks;

namespace EosCore.Common.Data.Trace
{
    using ObjectMemberSet = IDictionary<string, object?>;
    class ObjectSnapshot<T> : Snapshot, IDynamicMetaObjectProvider
        where T : class
    {
        protected override void doRefresh(ObjectMemberSet members)
        {
            foreach (var member in typeof(T).GetMembers(BindingFlags.Instance | BindingFlags.Public))
            {
                if (member.MemberType == MemberTypes.Field && member is FieldInfo fi)
                {
                    var value = fi.GetValue(Owner);
                    members[member.Name] = value;
                }
                else if (member.MemberType == MemberTypes.Property && member is PropertyInfo pi)
                {
                    if (pi.CanRead)
                    {
                        var value = pi.GetValue(Owner);
                        members[member.Name] = value;
                    }
                }
            }
        }

        public T Owner { get; private set; }

        public override object GetOwner() => Owner;

        public override Type? GetMemberType(string name)
        {
            return typeof(T).GetProperty(name)?.PropertyType ?? typeof(T).GetField(name)?.FieldType;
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
            var fi = typeof(T).GetField(key, BindingFlags.Instance | BindingFlags.Public);
            if (fi != null)
            {
                fi.SetValue(Owner, DbHelper.Convert(value, fi.FieldType));
            }
            else
            {
                var pi = typeof(T).GetProperty(key, BindingFlags.Instance | BindingFlags.Public);
                if (pi != null && pi.CanWrite)
                    pi.SetValue(Owner, DbHelper.Convert(value, pi.PropertyType));
            }
        }

        public ObjectSnapshot(T owner) : base()
        {
            Owner = owner;
            Refresh();
        }
    }
}
