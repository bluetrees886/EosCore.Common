using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EosCore.Common.Settings
{
    public class ConnectionSettings : IConnectionSettings
    {
        public ConnectionSettings(ISettingsNode configuration)
        {
            ConnectionStrings = CreateConnectionStringsCollection(configuration);
        }
        public ConnectionSettings()
        {
            ConnectionStrings = CreateConnectionStringsCollection();
        }
        public IConnectionStringSettingsCollection ConnectionStrings { get; private set; }
        public IConnectionStringSettings CreateConnectionStrings()
        {
            return new ConnectionStringSettings();
        }
        public IConnectionStringSettings CreateConnectionStrings(string name, string properties, string? providerName)
        {
            return new ConnectionStringSettings()
            {
                ProviderName = providerName,
                Name = name,
                ConnectionString = properties
            };
        }
        public IConnectionStringSettingsCollection CreateConnectionStringsCollection()
        {
            return new ConnectionStringSettingsCollection();
        }
        public IConnectionStringSettingsCollection CreateConnectionStringsCollection(ISettingsNode configuration)
        {
            return new ConnectionStringSettingsCollection(configuration);
        }
    }
}
