using EosCore.Common.Data.Linq.Expressions;
using EosCore.Common.Data.SqlBuilder.Expressions;
using System;
using System.Collections.Concurrent;
using System.Collections.Generic;
using System.Linq;
using System.Linq.Expressions;
using System.Reflection;
using System.Text;
using System.Threading.Tasks;

namespace EosCore.Common.Data.Linq.Visitors
{
    internal class ObjectMethodVisitor : BaseMethodVisitor, IMethodVisitor
    {
        private Delegate _doCall;
        private static bool _isCompatibled(ParameterInfo[] paramters, Type[] types)
        {
            if (paramters.Length == types.Length)
            {
                for (var i = 0; i < paramters.Length; i++)
                {
                    if (paramters[i].ParameterType != types[i])
                        return false;
                }
                return true;
            }
            return false;
        }
        private static Type[] _expressionParamterTypes = new Type[] { typeof(MethodCallExpression), typeof(ISqlExpression[]) };
        private static Func<T, string, MethodCallExpression, ISqlExpression[], ISqlExpression> _buildCall<T>()
        {
            Type type = typeof(T);
            var thisPara = Expression.Parameter(type);
            var namePara = Expression.Parameter(typeof(string));
            var nodePara = Expression.Parameter(typeof(MethodCallExpression));
            var argsPara = Expression.Parameter(typeof(ISqlExpression[]));
            var methods = type
                .GetMethods(BindingFlags.Public | BindingFlags.Instance)
                .Where(mi => mi.ReturnType == typeof(ISqlExpression) && _isCompatibled(mi.GetParameters(), _expressionParamterTypes))
                .ToArray();
            var switchCases = new SwitchCase[methods.Length];
            for (var i = 0; i < methods.Length; i++)
            {
                var method = methods[i];
                var call = Expression.Call(thisPara, method, nodePara, argsPara);
                switchCases[i] = Expression.SwitchCase(call, Expression.Constant(method.Name));
            }
            var othersMethod = type.GetMethod(nameof(Others));
            Expression defaultCall;
            if (othersMethod != null)
                defaultCall = Expression.Call(thisPara, othersMethod, nodePara, argsPara);
            else
                defaultCall = Expression.Throw(Expression.New(typeof(Exception).GetConstructor(new Type[] { typeof(string) })!, Expression.Constant($"Method {nameof(Others)} is not find!")));
            var st = Expression.Switch(namePara, defaultCall, switchCases);
            var lambda = Expression.Lambda<Func<T, string, MethodCallExpression, ISqlExpression[], ISqlExpression>>(st, thisPara, namePara, nodePara, argsPara);
            return lambda.Compile();
        }
        private static Delegate _doBuildCall(Type type)
        {
            var method = typeof(ObjectMethodVisitor).GetMethod(nameof(_buildCall), BindingFlags.Static | BindingFlags.NonPublic);
            return (Delegate)method!.MakeGenericMethod(type).Invoke(null, Array.Empty<object>())!;
        }

        public ObjectMethodVisitor()
        {
            _doCall = _doBuildCall(GetType());
        }
        public virtual ISqlExpression Call(MethodCallExpression node, params ISqlExpression[] args)
        {
            return (ISqlExpression)_doCall.DynamicInvoke(this, node.Method.Name, node, args)!;
        }
        public virtual ISqlExpression Others(MethodCallExpression node, params ISqlExpression[] args)
        {
            if (node.Method.IsStatic)
                return SqlExpression.Func(node.Method.Name, args.Skip(1).ToArray());
            else
                return SqlExpression.Func(node.Method.Name, args);
        }
        public virtual ISqlExpression ToString(MethodCallExpression node, params ISqlExpression[] args)
        {
            return SqlExpression.Cast(args[0], getSqlType(typeof(string)));
        }
        public virtual ISqlExpression Cast(MethodCallExpression node, params ISqlExpression[] args)
        {
            var exp = args[0];
            return exp;
        }
    }
}
