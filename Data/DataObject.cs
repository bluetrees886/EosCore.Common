using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EosCore.Common.Data
{
    [Serializable]
    public class DataObject
    {
        public string? TableName;
        public IDictionary<string, object?>? Value;
    }
}
