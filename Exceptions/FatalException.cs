using EosCore.Common.Logger;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EosCore.Common.Exceptions
{
    public class FatalException : BaseException
    {
        public FatalException(string message, int errorCode = StatusCode.ServiceErrorCodeBase)
            : base(message, errorCode)
        {
        }
        public FatalException(string message, System.Exception ex, int errorCode = StatusCode.ServiceErrorCodeBase)
            : base(message, errorCode, ex)
        {
        }
    }
}
