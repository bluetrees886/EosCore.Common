using EosCore.Common.Data.SqlBuilder.Expressions;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EosCore.Common.Data.SqlBuilder.Base
{
    internal class UserQueryExpressionBuilder : SqlBuilder<UserQueryExpression>, ISqlBuilder
    {
        private IEnumerable<string> _getParameterNames(ISqlBuilderContext context, IEnumerable<object?> ps)
        {
            foreach (var p in ps)
            {
                if (p == null)
                    yield return context.CreateParameter().ParameterName;
                else
                    yield return string.Join(",", context.CreateParameter(p).Select(pa => pa.ParameterName));
            }
        }
        public UserQueryExpressionBuilder(ISqlBuilderProvider provider) : base(provider)
        {
        }

        protected override void doBuildSql(UserQueryExpression expression, ISqlBuilderContext context)
        {
            if (expression.Parameters.Any())
                context.Append(string.Format(expression.Sql, _getParameterNames(context, expression.Parameters).ToArray()));
            else
                context.Append(expression.Sql);
        }
    }
}
