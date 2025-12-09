using System;
using System.Collections.Generic;
using System.Linq;
using System.Linq.Expressions;
using System.Text;
using System.Threading.Tasks;

namespace EosCore.Common.Data.SqlBuilder.Expressions
{
    public static class SelectSpecificationExtensions
    {
        public static SelectExpression Expression(this SelectSpecification expression)
        {
            if (expression is SelectExpression selectExpression)
                return selectExpression;
            return new SelectExpression(expression);
        }
    }
}
