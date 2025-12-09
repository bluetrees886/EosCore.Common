using EosCore.Common.Logger;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EosCore.Common.Exceptions
{
    public class BaseException : Exception
    {
        public BaseException(string message)
            : this(message, StatusCode.UnkowError)
        {
        }
        public BaseException(string message, int errorCode)
            : this(message, errorCode, null)
        {
        }
        public BaseException(string message, int errorCode, Exception? ex)
            : base(message, ex)
        {
            ErrCode = errorCode;
        }
        public int ErrCode
        {
            get;
            private set;
        }
    }
}
