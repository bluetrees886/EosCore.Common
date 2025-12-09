using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EosCore.Common.Data.SqlBuilder.Expressions
{
    public interface IOutputsExpression
    {
        internal protected abstract List<OutputExpression> outputs { get; }
        IEnumerable<OutputExpression> Outputs { get => outputs; }
    }
    public static class OutputsExpressionExtensions
    {
        public static T AddOutput<T>(this T expression, OutputExpression output)
            where T : IOutputsExpression
        {
            expression.outputs.Add(output);
            return expression;
        }
        public static T RemoveOutput<T>(this T expression, OutputExpression output)
            where T : IOutputsExpression
        {
            expression.outputs.Remove(output);
            return expression;
        }
        public static T ClearOutput<T>(this T expression)
            where T : IOutputsExpression
        {
            expression.outputs.Clear();
            return expression;
        }
    }
}
