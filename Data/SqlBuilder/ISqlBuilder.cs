using EosCore.Common.Data.SqlBuilder.Expressions;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Text;
using System.Threading.Tasks;

namespace EosCore.Common.Data.SqlBuilder
{
    public interface ISqlBuilder
    {
        void BuildSql(ISqlExpression expression, ISqlBuilderContext context);
    }
}
