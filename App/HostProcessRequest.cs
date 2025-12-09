using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading;
using System.Threading.Tasks;

namespace EosCore.Common.App
{
    internal class HostProcessRequest : IProcessRequest
    {
        private HostProcessContext _processContext;
        private dynamic? _context
        {
            get
            {
                return _processContext.context;
            }
        }
        public Uri? Url
        {
            get => _context?.Request?.Url;
        }

        public CancellationToken TimedOutToken => _context?.Request?.TimedOutToken;

        public HostProcessRequest(HostProcessContext processContext)
        {
            _processContext = processContext;
        }

        public string? GetFullUserHostAddress()
        {
            return _context?.Request?.GetFullUserHostAddress();
        }

        public string? GetPrimaryUserHostAddress()
        {
            return _context?.Request?.GetPrimaryUserHostAddress();
        }
    }
}
