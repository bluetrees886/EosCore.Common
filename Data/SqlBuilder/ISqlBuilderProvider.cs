using EosCore.Common.Data.SqlBuilder.Expressions;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EosCore.Common.Data.SqlBuilder
{
    public interface ISqlBuilderProvider
    {
        ISqlBuilder GetBuilder(Type type);
        ISqlBuilder GetBuilder<T>()
        {
            return GetBuilder(typeof(T));
        }
        ISqlBuilder GetBuilder(ISqlExpression expression)
        {
            return GetBuilder(expression.GetType());
        }
        string InitialBracket { get; }
        string ClosingBracket { get; }
        string NullText { get; }
        string AnyText { get; }
    }
}
