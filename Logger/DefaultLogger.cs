using System;
using System.Collections.Concurrent;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Xml.Linq;

namespace EosCore.Common.Logger
{
    public class DefaultLogger : ILogger
    {
        private ConcurrentDictionary<string, ILog> _logDic = new ConcurrentDictionary<string, ILog>();
        public ILog GetLog(string logggerName)
        {
            return _logDic.GetOrAdd(logggerName, (k) =>
            {
                return new DefaultLog(k);
            });
        }
        //public static ILogger Instance { get; } = new DefaultLogger();
    }
}
