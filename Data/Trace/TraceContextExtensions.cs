using EosCore.Common.Data.Linq;
using EosCore.Common.Data.Mapping;
using EosCore.Common.Data.SqlBuilder;
using EosCore.Common.Data.SqlBuilder.Expressions;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Linq.Expressions;
using System.Text;
using System.Threading;
using System.Threading.Tasks;

namespace EosCore.Common.Data.Trace
{
    public static class TraceContextExtensions
    {
        private static IEnumerable<SqlExpression> _doBuild(TraceContext context, IDataMapping mapping, ISqlExpressionResultList results)
        {
            var variables = SysVariables.Default();
            foreach (var item in context)
            {
                foreach (var exp in item.Build(mapping, variables, results))
                    yield return exp;
            }
        }
        private static void _doRecursResult(TraceContext context, IDataMapping mapping)
        {
            foreach (var item in context)
            {
                item.Concretize(mapping);
            }
        }
        public static SqlExpression Build(this TraceContext context, IDataMapping mapping, ISqlExpressionResultList results)
        {
            return SqlExpression.Block(_doBuild(context, mapping, results).ToArray());
        }
        public static SqlExpression Build(this TraceContext context, ISqlExpressionResultList results)
        {
            return Build(context, context.DataMapping, results);
        }
        public static SqlExpression Build(this TraceContext context)
        {
            return Build(context, context.DataMapping, ISqlExpressionResultList.Empty());
        }
        public static TraceContext Concretize(this TraceContext context, IDataMapping mapping)
        {
            _doRecursResult(context, mapping);
            return context;
        }
        public static TraceContext Concretize(this TraceContext context)
        {
            Concretize(context, context.DataMapping);
            return context;
        }
        public static TraceContext SaveChanges(this TraceContext context, IDataAccessor accessor)
        {
            var results = ISqlExpressionResultList.Default();
            var exp = Build(context, context.DataMapping, results);
            var data = exp.SelectObject(accessor);
            results.Accept(data);
            context.Concretize().Accept();
            return context;
        }
        public static async ValueTask<TraceContext> SaveChangesAsync(this TraceContext context, IDataAccessor accessor, CancellationToken cancellationToken)
        {
            var results = ISqlExpressionResultList.Default();
            var exp = Build(context, context.DataMapping, results);
            var data = await exp.SelectObjectAsync(accessor, cancellationToken);
            results.Accept(data);
            context.Concretize().Accept();
            return context;
        }
        public static IQueryable<T> Query<T>(this TraceContext context, IDataAccessor dataAccessor)
        {
            return dataAccessor.Query<T>(context.DataMapping);
        }
    }
    
}
