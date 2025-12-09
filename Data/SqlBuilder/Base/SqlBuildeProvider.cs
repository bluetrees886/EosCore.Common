using EosCore.Common.Data.SqlBuilder.Expressions;
using System;
using System.Collections.Concurrent;
using System.Collections.Generic;
using System.ComponentModel.Design;
using System.Diagnostics.CodeAnalysis;
using System.Linq;
using System.Reflection;
using System.Text;
using System.Threading.Tasks;

namespace EosCore.Common.Data.SqlBuilder.Base
{
    public class SqlBuildeProvider : ISqlBuilderProvider
    {
        private Type[] _builderConstructorParameterTypes = new[] { typeof(ISqlBuilderProvider) };
        private ConcurrentDictionary<Type, ISqlBuilder> _providers = new ConcurrentDictionary<Type, ISqlBuilder>();
        protected virtual Type? getSqlBuilderExpressionType(Type? type)
        {
            if (type != null && type != typeof(object))
            {
                if (type.IsGenericType)
                {
                    return type.GetGenericArguments().First();
                }
                return getSqlBuilderExpressionType(type.BaseType);
            }
            return null;
        }
        protected virtual void registeAssemblyBuilders(Assembly assembly, string? nm)
        {
            foreach (var type in assembly.GetTypes())
            {
                if (type.Namespace == nm && !type.IsAbstract && !type.ContainsGenericParameters)
                {
                    var cons = type.GetConstructor(BindingFlags.Public | BindingFlags.Instance, _builderConstructorParameterTypes);
                    if (cons != null)
                    {
                        var expType = getSqlBuilderExpressionType(type);
                        if (expType != null)
                            Register(expType, (builder) => (ISqlBuilder)cons.Invoke(new[] { builder }));
                    }
                }
            }
        }
        protected virtual void registeSelfBuilders(string? nm)
        {
            registeAssemblyBuilders(Assembly.GetExecutingAssembly(), nm);
        }
        protected virtual void initialize()
        {
            registeSelfBuilders(typeof(SqlBuilder).Namespace);
        }
        public static ISqlBuilderProvider Instance { get; private set; } = new SqlBuildeProvider();
        public void Register(Type type, Func<ISqlBuilderProvider, ISqlBuilder> getter)
        {
            _providers[type] = getter(this);
        }
        public bool Unregister(Type type)
        {
            return _providers.Remove(type, out _);
        }
        public void Ignore(Type type)
        {
            Register(type, (builder) => IgnoreSqlBuilder.Instance);
        }
        public void NotSupport(Type type)
        {
            Register(type, (builder) => NotSupportedSqlBuilder.Instance);
        }
        public virtual ISqlBuilder Default => NotSupportedSqlBuilder.Instance;

        public virtual string InitialBracket => "\"";
        public virtual string ClosingBracket => "\"";
        public virtual string NullText => "NULL";
        public virtual string AnyText => "*";

        public virtual ISqlBuilder GetBuilder(Type type)
        {
            if (_providers.TryGetValue(type, out ISqlBuilder? sqlBuilder))
                return sqlBuilder;
            ///如果类型是泛型类，那么搜索其基类注册的SqlBuilder，例如泛型表达式 <see cref="ParenthesizeExpression<T>"/>
            if (type.IsGenericType && type.BaseType != null)
                return GetBuilder(type.BaseType);
            if (type.IsAssignableTo(typeof(ISqlExpressionProxy)))
                return GetBuilder(typeof(ISqlExpressionProxy));
            return Default;
        }
        internal protected SqlBuildeProvider()
        {
            initialize();
        }
    }
}
