using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EosCore.Common.Data.SqlBuilder.Expressions
{
    public class ParameterExpression : IdentifierExpression
    {
        public ParameterExpression(string name) : base(name, ConstraintDirection.None)
        {

        }
        /// <summary>
        /// parameter can be concretized in build phase, use prxy expression if prxoy is not null.
        /// </summary>
        public ISqlExpression? Value { get; set; }
    }
}
