using EosCore.Common.Data.Mapping;
using EosCore.Common.Data.SqlBuilder.Expressions;
using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using System.Linq.Expressions;
using System.Runtime.CompilerServices;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using System.Xml.Linq;

namespace EosCore.Common.Data.Linq
{
    internal class Queryable : IQueryable, IOrderedQueryable, IEntityMapping
    {
        public ISqlExpression? Sql { get; private set; }
        public string[] Hints { get; private set; }
        public IEntityMapping EntityMapping { get; private set; }
        public Type ElementType { get; private set; }

        public Expression Expression { get; protected set; }

        public QueryProvider Provider { get; private set; }

        public string FullDataName => EntityMapping.FullDataName;

        //public IEnumerable<ForeignKey> ForeignKeys => EntityMapping.ForeignKeys;

        public IEnumerable<string> PrimaryKeys => EntityMapping.PrimaryKeys;
        public IEnumerable<string> ComputedColumns => EntityMapping.ComputedColumns;

        public IEnumerator GetEnumerator()
        {
            return Provider.Execute<IEnumerable>(Expression).GetEnumerator();
        }
        protected Queryable(QueryProvider provider, Type elementType, Expression expression, IEntityMapping entityMapping, string[] hints)
        {
            EntityMapping = entityMapping;
            Provider = provider;
            ElementType = elementType;
            Expression = expression;
            Hints = hints;
        }
        protected Queryable(QueryProvider provider, Type elementType, IEntityMapping entityMapping, string[] hints)
        {
            EntityMapping = entityMapping;
            Provider = provider;
            ElementType = elementType;
            Expression = Expression.Constant(this, typeof(IQueryable<>).MakeGenericType(elementType));
            Hints = hints;
        }
        protected Queryable(QueryProvider provider, Type elementType, IEntityMapping entityMapping, ISqlExpression sql)
        {
            EntityMapping = entityMapping;
            Provider = provider;
            ElementType = elementType;
            Sql = sql;
            Expression = Expression.Constant(this, typeof(IQueryable<>).MakeGenericType(elementType));
            Hints = Array.Empty<string>();
        }
        public static Queryable Create(QueryProvider provider, Type elementType, Expression expression, IEntityMapping entityMapping, params string[] hints)
        {
            var qtype = typeof(Queryable<>).MakeGenericType(elementType);
            var ret = (Queryable?)Activator.CreateInstance(qtype, provider, expression, entityMapping, hints);
            if (ret == null)
                throw new Exception($"Activator.CreateInstance return null result.");
            return ret;
        }

        public IEnumerable<string> GetForeignKeys(string mainName) => EntityMapping.GetForeignKeys(mainName);

        public IColumnMapping GetColumn(string name) => EntityMapping.GetColumn(name);
        public string DataName => EntityMapping.DataName;
        public string? DataSchema => EntityMapping.DataSchema;

        IQueryProvider IQueryable.Provider => Provider;
    }
    internal class Queryable<T> : Queryable, IQueryable<T>, IOrderedQueryable<T>, IAsyncEnumerable<T>
    {
        IEnumerator<T> IEnumerable<T>.GetEnumerator()
        {
            return Provider.Execute<IEnumerable<T>>(Expression).GetEnumerator();
        }

        IAsyncEnumerator<T> IAsyncEnumerable<T>.GetAsyncEnumerator(CancellationToken cancellationToken = default)
        {
            return Provider.ExecuteAsync<IAsyncEnumerable<T>>(Expression, cancellationToken).GetAsyncEnumerator(cancellationToken);
        }

        public Queryable(QueryProvider provider, Expression expression, IEntityMapping entityMapping, string[] hints) 
            : base(provider, typeof(T), expression, entityMapping, hints)
        {
        }
        public Queryable(QueryProvider provider, IEntityMapping entityMapping, string[] hints) 
            : base(provider, typeof(T), entityMapping, hints)
        {
        }
        public Queryable(QueryProvider provider, IEntityMapping entityMapping, ISqlExpression sql)
            : base(provider, typeof(T), entityMapping, sql)
        {
        }
    }
}
