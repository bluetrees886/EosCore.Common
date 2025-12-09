using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading;
using System.Threading.Tasks;

namespace EosCore.Common.App
{
    internal class HostProcessResponse : IProcessResponse
    {
        private HostProcessContext _processContext;
        private dynamic? _context
        {
            get
            {
                return _processContext.context;
            }
        }
        public HostProcessResponse(HostProcessContext processContext)
        {
            _processContext = processContext;
        }

        public CancellationToken ClientDisconnectedToken => _context?.Response?.ClientDisconnectedToken;
    }
}
