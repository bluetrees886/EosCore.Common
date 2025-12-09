using EosCore.Common.Data.SqlBuilder.Expressions;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Linq.Expressions;
using System.Text;
using System.Threading.Tasks;

namespace EosCore.Common.Data.Linq.Visitors
{
    internal interface IExpressionTypeVisitor
    {
        ISqlExpression Visit(Expression node, ExpressionType expressionType, params ISqlExpression[] args);
    }
}
