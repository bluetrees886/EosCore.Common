using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EosCore.Common.Data.Exceptions
{
    internal class DataMappingException : Exception
    {
        public DataMappingException(string? message) : base(message)
        {
        }
    }
}
