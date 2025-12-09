using EosCore.Common.Data.SqlBuilder.Expressions;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EosCore.Common.Data.SqlBuilder.Base
{
    internal abstract class BaseIdentifierExpressionBuilder<T> : SqlBuilder<T>, ISqlBuilder
        where T : ISqlConstraintExpression
    {
        public BaseIdentifierExpressionBuilder(ISqlBuilderProvider provider) : base(provider) { }
        protected virtual string getSourceName(T expression, ISqlBuilderContext context)
        {
            if (expression.Offset != null)
                return context.GetSourceOffsetName(expression.Offset.Value);
            return context.CurrentSourceName;
        }
        protected virtual string getTargetName(T expression, ISqlBuilderContext context)
        {
            string name;
            if (expression.Offset != null)
            {
                name = context.GetTargeOffsetName(expression.Offset.Value);
                if (string.IsNullOrEmpty(name))
                    name = context.GetSourceOffsetName(expression.Offset.Value);
            }
            else
            {
                name = context.CurrentTargetName;
                if (string.IsNullOrEmpty(name))
                    name = context.CurrentSourceName;
            }
            return name;
        }
        protected virtual string? getConstraintName(T expression, ISqlBuilderContext context)
        {
            switch (expression.Direction)
            {
                case ConstraintDirection.Source:
                    return getSourceName(expression, context);
                case ConstraintDirection.Target:
                    return getTargetName(expression, context);
                case ConstraintDirection.None:
                    return null;
                default:
                    return null;
            }
        }
    }
}
