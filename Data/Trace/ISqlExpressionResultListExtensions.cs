using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EosCore.Common.Data.Trace
{
    using DynamicObjectSet = IEnumerable<IEnumerable<dynamic>>;
    public static class ISqlExpressionResultListExtensions
    {
        public static void Accept(this ISqlExpressionResultList results, DynamicObjectSet data)
        {
            using (var emt = results.GetEnumerator())
            {
                foreach (var dataItem in data)
                {
                    if (!emt.MoveNext())
                        break;
                    emt.Current.Accept(dataItem);
                }
            }
        }
    }
}
