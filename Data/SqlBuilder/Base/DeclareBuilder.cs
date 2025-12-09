using EosCore.Common.Data.SqlBuilder.Expressions;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EosCore.Common.Data.SqlBuilder.Base
{
    internal class DeclareBuilder : SqlBuilder<DeclareExpression>, ISqlBuilder
    {
        protected override void doBuildSql(DeclareExpression expression, ISqlBuilderContext context)
        {
            context.Append("DECLARE ");
            context.Append(expression.Name);
            context.Append(" ");
            context.Append(expression.DbType);
            if (!expression.Value.IsNullOrEmpty())
            {
                context.Append("=(");
                Dispatch(expression.Value, context);
                context.Append(")");
            }
        }

        public DeclareBuilder(ISqlBuilderProvider provider) : base(provider)
        {
        }
    }
}
