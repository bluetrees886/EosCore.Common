using EosCore.Common.Data.Mapping;
using EosCore.Common.Data.SqlBuilder.Expressions;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Linq.Expressions;
using System.Text;
using System.Threading.Tasks;
using System.Xml.Linq;

namespace EosCore.Common.Data.Linq
{
    public static class IDataAccessorExtensions
    {
        public static IQueryable<T> Query<T>(this IDataAccessor accessor, ISqlExpression expression, IDataMapping? mapping = default)
        {
            var provider = new QueryProvider(accessor, RuntimeDataMapping.Create(mapping));
            var queryable = (Queryable<T>)provider.CreateQuery<T>(expression);
            return queryable;
        }
        public static IQueryable<T> Query<T>(this IDataAccessor accessor, IDataMapping? mapping = default)
        {
            var provider = new QueryProvider(accessor, RuntimeDataMapping.Create(mapping));
            var queryable = (Queryable<T>)provider.CreateQuery<T>();
            return queryable;
        }
        public static IQueryable<T> QueryWith<T>(this IDataAccessor accessor, IDataMapping? mapping = default, params string[] hints)
        {
            var provider = new QueryProvider(accessor, RuntimeDataMapping.Create(mapping));
            var queryable = (Queryable<T>)provider.CreateQueryWith<T>(hints);
            return queryable;
        }
    }
}
