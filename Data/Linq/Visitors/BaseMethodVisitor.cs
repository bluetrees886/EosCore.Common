using EosCore.Common.Data.Linq.Expressions;
using EosCore.Common.Data.SqlBuilder.Expressions;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EosCore.Common.Data.Linq.Visitors
{
    internal class BaseMethodVisitor
    {
        protected virtual string getSqlType(Type type)
        {
            if (type == typeof(long) || type == typeof(ulong))
                return "BIGINT";
            if (type == typeof(int) || type == typeof(uint))
                return "INTEGER";
            if (type == typeof(short) || type == typeof(ushort))
                return "SMALLINT";
            //if (type == typeof(byte) || type == typeof(sbyte))
            //    return "TINYINT";
            if (type == typeof(float))
                return "FLOAT";
            if (type == typeof(double))
                return "DOUBLE PRECISION";
            if (type == typeof(decimal))
                return "DECIMAL";
            if (type == typeof(DateTime))
                return "DATETIME";
            if (type == typeof(DateTimeOffset))
                return "TIMESTAMP";
            if (type == typeof(bool))
                return "BIT";
            if (type == typeof(string))
                return "CHARACTER VARYING";
            return "";
        }
        protected ISqlExpression concretizeGroupJoin(ISqlExpression expression)
        {
            if (expression is GroupJoinProxyExpression joinGroupExp)
            {
                var selectExp = joinGroupExp.Expression.Select();
                var result = joinGroupExp.CurrentResult;
                if (result != null)
                {
                    result.ConfirmOffset();
                    var field = result.Field;
                    if (field != null)
                        selectExp.SetField(field);
                }
                return selectExp;
            }
            return expression;
        }
        protected ISqlExpression confirmPredicate(ISqlExpression expression, params BinaryExpression[] args)
        {
            if (args.Length > 0)
            {
                if (expression is SelectExpression select)
                {
                    if (select.Fields == null || !select.Fields.Any(f => f is NamedExpression nf && !string.IsNullOrEmpty(nf.Name) && nf.Name != nf.Expression?.GetName()))
                    {
                        select.AddConditions(args);
                        return select;
                    }
                }
                return expression.SelectWhere(args);
            }
            return expression;
        }
    }
}
