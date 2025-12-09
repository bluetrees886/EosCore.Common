using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading;
using System.Threading.Tasks;

namespace EosCore.Common.App
{
    public interface IProcessResponse
    {
        CancellationToken ClientDisconnectedToken
        {
            get;
        }
    }
}
