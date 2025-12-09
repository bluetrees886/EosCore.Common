using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EosCore.Common.Settings
{
    public interface IConnectionStringSettings
    {
        string? Name { get; set; }
        string? ConnectionString { get; set; }
        string? ProviderName { get; set; }
    }
}
