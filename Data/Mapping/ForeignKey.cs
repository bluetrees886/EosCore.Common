using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EosCore.Common.Data.Mapping
{
    public struct ForeignKey
    {
        public string MainName { get; private set; }

        public string Key { get; private set; }
        public ForeignKey(string mainName, string key)
        {
            MainName = mainName;
            Key = key;
        }
    }
}
