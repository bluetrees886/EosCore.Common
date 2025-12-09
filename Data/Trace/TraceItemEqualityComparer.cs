using EosCore.Common.Data.Mapping;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EosCore.Common.Data.Trace
{
    public class TraceItemEqualityComparer : IEqualityComparer<ITraceItem>
    {
        private IEntityMapping? _getEntity(ITraceItem value)
        {
            if (DataMapping != null && DataMapping.TryGetEntity(value.Name, out var ret))
                return ret;
            return default;
        }
        public IDataMapping? DataMapping
        {
            get;
            set;
        }
        public bool Equals(ITraceItem? x, ITraceItem? y)
        {
            if (x == y)
                return true;
            if (x == null || y == null)
                return false;
            var xo = x.Target.GetOwner();
            var yo = y.Target.GetOwner();
            if (xo == null || yo == null)
                return false;
            if (xo == yo)
                return true;
            var xe = _getEntity(x);
            var ye = _getEntity(y);
            if (xe == null || ye == null)
                return false;
            if (!xe.PrimaryKeys.Any() || !ye.PrimaryKeys.Any())
                return false;
            if (!xe.PrimaryKeys.SequenceEqual(ye.PrimaryKeys))
                return false;
            foreach (var key in xe.PrimaryKeys)
            {
                if (x.Target[key] != y.Target[key])
                    return false;
            }
            return true;
        }
        public int GetHashCode(ITraceItem? obj)
        {
            if (obj == null)
                return 0;
            var nameHash = obj.Name.GetHashCode();
            var owner = obj.Target.GetOwner();
            var entity = _getEntity(obj);
            if (entity == null)
                return nameHash ^ owner.GetHashCode();
            if (!entity.PrimaryKeys.Any())
                return nameHash ^ owner.GetHashCode();
            foreach (var key in entity.PrimaryKeys)
            {
                var keyValue = obj.Target[key];
                if (keyValue != null)
                    nameHash ^= keyValue.GetHashCode();
            }
            return nameHash;
        }
        public TraceItemEqualityComparer(IDataMapping? dataMapping)
        {
            DataMapping = dataMapping;
        }
    }
}
