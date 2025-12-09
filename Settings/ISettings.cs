using System;
using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EosCore.Common.Settings
{
    public interface ISettings
    {
        public string? this[string key] { get; set; }
        IEnumerable<string> Keys { get; }
        bool Exists(string key);
        string? Get(string key, bool isThrowException, string? defValue = null);
        bool TryGet(string key, [NotNullWhen(true)] out string? value);
        ISettingsNode GetNode(string key);
        IEnumerable<ISettingsNode> GetChildren();
    }
}
