using EosCore.Common.Data.SqlBuilder.Expressions;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EosCore.Common.Data.SqlBuilder.Base
{
    public class StandardBuilder : ISqlBuilder
    {
        public void BuildSql(ISqlExpression expression, ISqlBuilderContext context)
        {
            SqlBuildeProvider.Instance.GetBuilder(expression).BuildSql(expression, context);
        }

        public static ISqlBuilder Instance { get; private set; } = new StandardBuilder();
    }
}
