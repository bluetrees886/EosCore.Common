using EosCore.Common.Logger;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace EosCore.Common.Exceptions
{
    public class FriendlyException : BaseException
    {
        public FriendlyException(string message, int errorCode = StatusCode.FrendlyErrorCodeBase)
            : base(message, errorCode)
        {
        }
        public FriendlyException(string message, System.Exception ex, int errorCode = StatusCode.FrendlyErrorCodeBase)
            : base(message, errorCode, ex)
        {
        }
    }
}
