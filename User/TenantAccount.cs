using System;
using System.Collections.Generic;
using System.Dynamic;
using System.Linq;
using System.Security.Principal;
using System.Text;
using System.Threading.Tasks;

namespace EosCore.Common.User
{
    public sealed class TenantAccount : ITenantAccount
    {
        public long Id
        {
            get
            {
                return Tenant.Id;
            }
        }
        public string Data
        {
            get;
            private set;
        }
        public dynamic Tenant
        {
            get;
            private set;
        }
        public string Name
        {
            get
            {
                return Tenant.Name;
            }
        }

        static dynamic _emptyTenant;
        static TenantAccount()
        {
            _emptyTenant = new ExpandoObject();
            _emptyTenant.Id = 0;
            _emptyTenant.Name = string.Empty;
        }
        public TenantAccount(dynamic tenant, string data = "")
        {
            if (tenant == null)
                Tenant = _emptyTenant;
            else
                Tenant = tenant;
            if (data == null)
                Data = string.Empty;
            else
                Data = data;
        }
    }
}
