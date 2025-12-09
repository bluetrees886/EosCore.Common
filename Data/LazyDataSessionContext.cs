using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EosCore.Common.Data
{
    class LazyDataSessionContext : MarshalByRefObject, IDataSessionContext
    {
        //string.Empty表示不需要设置
        private static Func<string> _defaultGetUserId = () => string.Empty;
        private static Func<DateTimeOffset> _defaultGetNow = () => DateTimeOffset.Now;
        private static Func<Guid> _defaultGetGuid = () => Guid.NewGuid();

        private Func<string> _getUserId;
        private Func<DateTimeOffset> _getNow;
        private Func<Guid> _getGuid;

        public string UserId => _getUserId();

        public DateTimeOffset Now => _getNow();

        public Guid Guid => _getGuid();
        public LazyDataSessionContext(Func<string>? getUserId, Func<DateTimeOffset>? getNow, Func<Guid>? getGuid)
        {
            _getUserId = getUserId ?? _defaultGetUserId;
            _getNow = getNow ?? _defaultGetNow;
            _getGuid = getGuid ?? _defaultGetGuid;
        }
        public static LazyDataSessionContext Default { get; } = new LazyDataSessionContext(null, null, null);
    }
}
