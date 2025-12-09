using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EosCore.Common.Data.SqlBuilder.Expressions
{
    public static class OutputExpressionExtensions
    {
        public static OutputExpression Inserted(this OutputExpression expression, params string[] fields)
        {
            expression.AddInserts(fields.Select(f => SqlExpression.NamedIdentifier(f)));
            return expression;
        }
        public static OutputExpression Deleted(this OutputExpression expression, params string[] fields)
        {
            expression.AddDeleteds(fields.Select(f => SqlExpression.NamedIdentifier(f)));
            return expression;
        }
        public static OutputExpression Inserted(this OutputExpression expression, params NamedExpression[] fields)
        {
            expression.AddInserts(fields);
            return expression;
        }
        public static OutputExpression Deleted(this OutputExpression expression, params NamedExpression[] fields)
        {
            expression.AddDeleteds(fields);
            return expression;
        }
        public static OutputExpression IntoParameter(this OutputExpression expression, string identifier)
        {
            expression.IntoTarget = SqlExpression.Parameter(identifier);
            return expression;
        }
        public static OutputExpression IntoTable(this OutputExpression expression, string identifier)
        {
            expression.IntoTarget = SqlExpression.Identifier(identifier);
            return expression;
        }
        public static OutputExpression Into(this OutputExpression expression, IdentifierExpression identifier)
        {
            expression.IntoTarget = identifier;
            return expression;
        }
    }
}
