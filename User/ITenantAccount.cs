using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EosCore.Common.User
{
    public interface ITenantAccount
    {
        long Id
        {
            get;
        }
        string Name
        {
            get;
        }
    }
}
