using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EosCore.Common.Data.Mapping
{
    public static class IDataMappingExtensions
    {
        public static IDataMapping Link(this IDataMapping mapping, params IDataMapping[] links)
        {
            return new LinkedDataMapping(links.Prepend(mapping));
        }
    }
}
