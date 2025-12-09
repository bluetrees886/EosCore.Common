using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EosCore.Common.Logger
{
    public interface ILogger
    {
        ILog GetLog(string name);
    }
}
