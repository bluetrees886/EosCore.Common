using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EosCore.Common.Caching
{
    public interface ICacheBuilder
    {
        ICache GetCache(string name);
    }
}
