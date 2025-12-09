using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EosCore.Common.Settings
{
    public class ConnectionStringSettings : IConnectionStringSettings
    {
        public string? Name { get; set; }
        public string? ConnectionString { get; set; }
        public string? ProviderName { get; set; }
        public static ConnectionStringSettings? From(ISettingsNode? section)
        {
            if (section == null)
                return null;
            return new ConnectionStringSettings()
            {
                Name = section.Key,
                ConnectionString = section.Value ?? section.GetNode("Value").Value,
                ProviderName = section.GetNode("ProviderName").Value
            };
        }
        public static ConnectionStringSettings? From(IConnectionStringSettings? section)
        {
            if (section == null)
                return null;
            if (section is ConnectionStringSettings settings)
                return settings;
            return new ConnectionStringSettings()
            {
                Name = section.Name,
                ConnectionString = section.ConnectionString,
                ProviderName = section.ProviderName
            };
        }
    }
}
