using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EosCore.Common.App
{
    public interface ISubscriptionToken
    {
        bool IsActive { get; }

        void Unsubscribe();
    }
}
