using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EosCore.Common.Settings
{
    public interface IConnectionSettings
    {
        IConnectionStringSettingsCollection ConnectionStrings { get; }
        IConnectionStringSettingsCollection CreateConnectionStringsCollection();
        IConnectionStringSettings CreateConnectionStrings();
        IConnectionStringSettings CreateConnectionStrings(string name, string properties, string? providerName);
    }
}
