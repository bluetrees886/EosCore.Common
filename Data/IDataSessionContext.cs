using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EosCore.Common.Data
{
    public interface IDataSessionContext
    {
        string UserId
        {
            get;
        }
        DateTimeOffset Now
        {
            get;
        }
        Guid Guid
        {
            get;
        }
    }
}
