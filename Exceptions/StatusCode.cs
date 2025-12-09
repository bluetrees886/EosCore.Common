using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Text;
using System.Threading.Tasks;

namespace EosCore.Common.Exceptions
{
    public class StatusCode
    {
        public const int ClientErrorCodeBase = 450;
        public const int FrendlyErrorCodeBase = 208;
        public const int ServiceErrorCodeBase = 511;
        public const int UnkowError = ClientErrorCodeBase;
        public const int UnhandledError = ServiceErrorCodeBase;
        public const int Unauthorized = (int)HttpStatusCode.Unauthorized;
    }
}
