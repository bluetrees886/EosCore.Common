using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EosCore.Common.Data
{
    public interface IWrapable<T>
    {
        T Inner
        {
            get;
        }
        bool IsWraped
        {
            get;
        }
    }
}
