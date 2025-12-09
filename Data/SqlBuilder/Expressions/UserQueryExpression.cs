using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EosCore.Common.Data.SqlBuilder.Expressions
{
    public class UserQueryExpression : SqlExpression
    {
        private string _sql;
        private object?[] _paramters;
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
        public override bool IsEmpty => string.IsNullOrEmpty(_sql);
        public string Sql => _sql;
        public IEnumerable<object?> Parameters => _paramters;
        public UserQueryExpression(string sql, params object?[] paramters) : base()
        {
            _sql = sql;
            _paramters = paramters;
        }
    }
}
