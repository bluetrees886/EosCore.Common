using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EosCore.Common.App
{
    public class ProcessContext
    {
        private const string _name = nameof(ProcessContext) + "." + nameof(Current);
        public static IProcessContext Current
        {
            get
            {
                if (CallContext.GetData(_name) is IProcessContext current)
                    return current;
                if (ProcessContextProvider.Instance.TryGetProcessContext(out IProcessContext? ctx))
                    return ctx;
                return _context;
            }
            set
            {
                CallContext.SetData(_name, value);
            }
        }
        private static IProcessContext _context = new HostProcessContext();
        private ProcessContext()
        {

        }
    }
}
