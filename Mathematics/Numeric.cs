using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EosCore.Common.Mathematics
{
    public static class Numeric
    {
        public static decimal ChinaRound(decimal value, int decimals)
        {
            if (value < 0m)
            {
                return Math.Round(value + 5m / (decimal)Math.Pow(10, decimals + 1), decimals, MidpointRounding.AwayFromZero);
            }
            else
            {
                return Math.Round(value, decimals, MidpointRounding.AwayFromZero);
            }
        }

    }
}
