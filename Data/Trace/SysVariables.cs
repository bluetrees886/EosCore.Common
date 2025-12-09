using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EosCore.Common.Data.Trace
{
    public class SysVariables : ISysVariables
    {
        private int idx = 0;
        public static SysVariables Default() => new SysVariables();
        public string New(string name = "var")
        {
            return Current = $"@{name}{idx++}";
        }
        public string Current
        {
            get;
            private set;
        } = string.Empty;
    }
    public interface ISysVariables
    {
        string New(string name = "var");
        string Current { get; }
    }
}
