using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace EosCore.Common.Data.SqlBuilder.Expressions
{
    public class UnionExpression : SqlExpression, IPartableExpression
    {
        private IEnumerable<ISqlExpression> _sqlExpressions;
        public override bool IsEmpty { get => !_sqlExpressions.Any(); }
        public override bool IsComplex => true;
        public UnionType Type { get; set; }
        public virtual IEnumerable<ISqlExpression> ListParts()
        {
            if (_sqlExpressions != null)
            {
                foreach (var sqlExpression in _sqlExpressions)
                {
                    yield return sqlExpression;
                }
            }
        }
        public UnionExpression(IEnumerable<SqlExpression> sqlExpressions, UnionType type = UnionType.Default)
            : base()
        {
            _sqlExpressions = sqlExpressions;
            Type = type;
        }
        public UnionExpression(UnionType type = UnionType.Default, params ISqlExpression[] sqlExpressions)
            : base()
        {
            _sqlExpressions = sqlExpressions;
            Type = type;
        }
    }
    public enum UnionType
    {
        Default = 0,
        All = 1
    }
}
