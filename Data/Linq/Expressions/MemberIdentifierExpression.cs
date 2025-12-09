using EosCore.Common.Data.SqlBuilder.Expressions;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Linq.Expressions;
using System.Text;
using System.Threading.Tasks;

namespace EosCore.Common.Data.Linq.Expressions
{
    internal class MemberIdentifierExpression :
        ProxyExpression<IdentifierExpression>, 
        ISqlConstraintExpression,
        ISqlNameExpression,
        IInheritedExpression
    {
        public MemberIdentifierExpression(MemberExpression linq, ISqlExpression parent, string name, ConstraintDirection direction, int? offset = null)
            : base(SqlExpression.Identifier(name, direction, offset))
        {
            Parent = parent;
        }
        public ISqlExpression? Parent { get; set; }
        public int? Offset { get => Expression.Offset; set => Expression.Offset = value; }
        public ConstraintDirection Direction { get => Expression.Direction; set => Expression.Direction = value; }
        public string? Name { get => Expression.Name; set => Expression.Name = value; }
    }
}
