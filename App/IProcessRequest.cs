using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading;
using System.Threading.Tasks;

namespace EosCore.Common.App
{
    public interface IProcessRequest
    {
        Uri? Url { get; }
        string? GetFullUserHostAddress();
        string? GetPrimaryUserHostAddress();
        CancellationToken TimedOutToken
        {
            get;
        }
    }
}
