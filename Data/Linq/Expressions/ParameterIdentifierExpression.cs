using EosCore.Common.Data.SqlBuilder.Expressions;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Linq.Expressions;
using System.Text;
using System.Threading.Tasks;

namespace EosCore.Common.Data.Linq.Expressions
{
    internal class ParameterIdentifierExpression :
        ProxyExpression<SysIdentifierExpression>,
        ISqlConstraintExpression,
        ISqlNameExpression
    {
        public ParameterIdentifierExpression(System.Linq.Expressions.ParameterExpression linq, string? name, ConstraintDirection direction, int? offset = null)
            : base(SysIdentifierExpression.Any(offset, direction))
        {
            Name = name;
        }
        public override ISqlExpression GetInner()
        {
            return Value ?? base.GetInner();
        }
        /// <summary>
        /// parameter can be concretized in build phase, use prxy expression if prxoy is not null.
        /// </summary>
        public ISqlExpression? Value { get; set; }
        public int? Offset { get => Expression.Offset; set => Expression.Offset = value; }
        public ConstraintDirection Direction { get => Expression.Direction; set => Expression.Direction = value; }
        public string? Name { get; set; }
    }
}
