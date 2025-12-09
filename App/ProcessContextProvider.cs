using System;
using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EosCore.Common.App
{
    public class ProcessContextProvider
    {
        private object _listObject = new object();
        private System.Collections.Concurrent.ConcurrentBag<IProcessContextProvider> _list = new System.Collections.Concurrent.ConcurrentBag<IProcessContextProvider>();
        public void Use(IProcessContextProvider provider)
        {
            if (provider == null)
                throw new ArgumentNullException(nameof(provider));
            lock (_listObject)
            {
                if (!_list.Any(environment => environment == provider))
                    _list.Add(provider);
            }
        }

        private bool _doTryGetProcessContext([NotNullWhen(true)]out IProcessContext? processContext)
        {
            foreach (var item in _list)
            {
                if (item.TryGetProcessContext(out processContext))
                    return true;
            }
            processContext = default;
            return false;
        }
        public bool TryGetProcessContext([NotNullWhen(true)]out IProcessContext? processContext)
        {
            return _doTryGetProcessContext(out processContext);
        }
        public static ProcessContextProvider Instance
        {
            get;
        } = new ProcessContextProvider();
        private ProcessContextProvider()
        {
        }
    }
}
