using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EosCore.Common.Settings
{
    public interface ISettingsNode : ISettings
    {
        public string Key { get; }
        public string? Value { get; set; }
        public string Path { get; }
    }
}
