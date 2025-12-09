using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using System.Text;
using System.Threading.Tasks;

namespace EosCore.Common.Dynamic
{
    public class MethodType
    {
        public IEnumerable<MethodInfo> MethodsInfo;
        public Type Type;
        public MethodType(IEnumerable<MethodInfo> methodsInfo, Type type)
        {
            MethodsInfo = methodsInfo;
            Type = type;
        }
    }
}
