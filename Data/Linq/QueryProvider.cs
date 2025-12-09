using EosCore.Common.Data.Linq.Expressions;
using EosCore.Common.Data.Mapping;
using EosCore.Common.Data.SqlBuilder.Expressions;
using System;
using System.Collections;
using System.Collections.Concurrent;
using System.Collections.Generic;
using System.Linq;
using System.Linq.Expressions;
using System.Reflection;
using System.Reflection.Metadata;
using System.Runtime.CompilerServices;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using System.Xml.Linq;

namespace EosCore.Common.Data.Linq
{
    internal class QueryProvider : IQueryProvider, IAsyncQueryProvider, ISqlQueryProvider
    {
        private IDataAccessor _accessor;
        private IDataMapping _mapping;
        private static Type? _getElementType(Type type)
        {
            if (type.IsAssignableTo(typeof(IEnumerable)))
            {
                if (type.IsGenericType)
                {
                    return type.GenericTypeArguments[0];
                }
                return type;
            }
            return type.GetElementType();
        }
        protected virtual ISqlExpression visitBuild(Expression expression)
        {
            var visitor = new SqlExpressionVisitor(_mapping);
            visitor.Visit(expression);
            return visitor.BuildSql();
        }
        protected virtual Type getResultType(Type type)
        {
            if (type.IsGenericType && type.IsAssignableTo(typeof(IEnumerable)))
            {
                return type.GenericTypeArguments[0];
            }
            return type;
        }
        private static ConcurrentDictionary<MethodInfo, Delegate?> _callBag = new ConcurrentDictionary<MethodInfo, Delegate?>();
        protected virtual Func<object, T>? findMethod<T>(Expression expression)
        {
            if (expression is MethodCallExpression callExpression)
            {
                var callMethod = callExpression.Method;
                return (Func<object, T>?)_callBag.GetOrAdd(callMethod, (source) =>
                {
                    if (callMethod.Name != nameof(Enumerable.Count) &&
                    callMethod.Name != nameof(Enumerable.LongCount))
                    {
                        foreach (var method in typeof(Enumerable).GetMethods(BindingFlags.Public | BindingFlags.Static))
                        {
                            if (method.Name == callMethod.Name &&
                                method.IsGenericMethod == callMethod.IsGenericMethod)
                            {
                                if (method.GetGenericArguments().Length == 1)
                                {
                                    var parameters = method.GetParameters();
                                    if (parameters.Length == 1)
                                    {
                                        if (parameters[0].ParameterType.IsAssignableTo(typeof(IEnumerable)))
                                        {
                                            return new Func<object, T?>((list) => (T?)method.MakeGenericMethod(typeof(T)).Invoke(typeof(Enumerable), new object[] { list }));
                                        }
                                    }
                                }
                            }
                        }
                    }
                    return default;
                });
            }
            return default;
        }
        protected virtual object? getResultValue(Expression expression, object? value, Type type)
        {
            if (type.IsGenericType && type.IsAssignableTo(typeof(IEnumerable)))
            {
                return value;
            }
            if (value != null)
                return ((IEnumerable<object>)value).FirstOrDefault();
            return default;
        }
        protected virtual T getResultValue<T>(Expression expression, object value)
        {
            var type = typeof(T);
            if (type.IsGenericType && type.IsAssignableTo(typeof(IEnumerable)))
            {
                return (T)value;
            }
            if (value is IEnumerable<T> list)
            {
                var call = findMethod<T>(expression);
                if (call != null)
                {
                    return call(list);
                }
                return list.First();
            }
            return (T)value;
            //throw new InvalidOperationException("The value is empty sequence or null");
        }
        public IQueryable CreateQuery(Expression expression)
        {
            Type? elementType = _getElementType(expression.Type);

            if (elementType == null)
                throw new NotSupportedException($"expression type {expression.Type} has not element type.");

            var entityMapping = _mapping.GetEntity(elementType);
            return Queryable.Create(this, elementType, expression, entityMapping);
        }
        public IQueryable CreateQueryWith(Expression expression, params string[] hints)
        {
            Type? elementType = _getElementType(expression.Type);

            if (elementType == null)
                throw new NotSupportedException($"expression type {expression.Type} has not element type.");

            var entityMapping = _mapping.GetEntity(elementType);
            return Queryable.Create(this, elementType, expression, entityMapping, hints);
        }
        public IQueryable<TElement> CreateQuery<TElement>(Expression expression)
        {
            var entityMapping = _mapping.GetEntity<TElement>();
            return new Queryable<TElement>(this, expression, entityMapping, Array.Empty<string>());
        }
        public IQueryable<TElement> CreateQueryWith<TElement>(Expression expression, params string[] hints)
        {
            var entityMapping = _mapping.GetEntity<TElement>();
            return new Queryable<TElement>(this, expression, entityMapping, hints);
        }
        public IQueryable<TElement> CreateQuery<TElement>()
        {
            var entityMapping = _mapping.GetEntity<TElement>();
            return new Queryable<TElement>(this, entityMapping, Array.Empty<string>());
        }
        public IQueryable<TElement> CreateQuery<TElement>(ISqlExpression sql)
        {
            var entityMapping = _mapping.GetEntity<TElement>();
            return new Queryable<TElement>(this, entityMapping, sql);
        }
        public IQueryable<TElement> CreateQueryWith<TElement>(params string[] hints)
        {
            var entityMapping = _mapping.GetEntity<TElement>();
            return new Queryable<TElement>(this, entityMapping, hints);
        }

        public object? Execute(Expression expression)
        {
            //var exp = build(expression);
            var exp = BuildSql(expression);
            var type = getResultType(expression.Type);
            var result = exp.SelectData(_accessor, type);
            return getResultValue(expression, result, expression.Type);
        }

        public TResult Execute<TResult>(Expression expression)
        {
            //var exp = build(expression);
            var exp = BuildSql(expression);
            var type = getResultType(typeof(TResult));
            var result = exp.SelectData(_accessor, type);
            return getResultValue<TResult>(expression, result);
        }
        public QueryProvider(IDataAccessor accessor, IDataMapping mapping)
        {
            _accessor = accessor;
            _mapping = mapping;
        }
        public ISqlExpression BuildSql(Expression expression)
        {
            return visitBuild(expression/*.ReduceExtensions()*/);
        }
        private static MethodInfo _doExecuteAsyncMethodInfo;
        static QueryProvider()
        {
            _doExecuteAsyncMethodInfo = typeof(QueryProvider).GetMethod(nameof(_doExecuteAsync), BindingFlags.NonPublic | BindingFlags.Instance)!;
        }
        private async IAsyncEnumerable<T> _doExecuteAsync<T>(Expression expression, [EnumeratorCancellation] CancellationToken cancellationToken = default)
        {
            var exp = BuildSql(expression);
            var elementType = getResultType(typeof(T));
            await foreach (var item in (IAsyncEnumerable<T>)exp.SelectDataAsync(_accessor, elementType, cancellationToken))
                yield return item;
        }
        public TResult ExecuteAsync<TResult>(Expression expression, CancellationToken cancellationToken = default)
        {
            //here get expression.Type, TResult will is IAsyncEnumerable,but IAsyncEnumerable has not a none genric base type
            var elementType = getResultType(expression.Type);
            var call = _doExecuteAsyncMethodInfo.MakeGenericMethod(elementType);
            return (TResult)call.Invoke(this, new object[] { expression, cancellationToken })!;
        }
    }
}
