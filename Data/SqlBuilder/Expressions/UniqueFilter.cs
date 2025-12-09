using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EosCore.Common.Data.SqlBuilder.Expressions
{
    public class UniqueFilter : SqlExpression
    {
        public static UniqueFilter Value { get; } = new UniqueFilter();
        private UniqueFilter() : base()
        {

        }
    }
}
