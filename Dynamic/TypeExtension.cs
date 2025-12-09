using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using System.Text;
using System.Threading.Tasks;

namespace EosCore.Common.Dynamic
{
    public static class TypeExtension
    {
        //static class InnerType<T> : IInnerType
        //{
        //    public static object? Default { get => default(T); }
        //    public static object? ChangeType(object? value)
        //    {
        //        if (value == null)
        //            return default(T);
        //        return (T)value;
        //    }

        //    object? IInnerType.Value => Default;
        //    object? IInnerType.ChangeType(object? value) => ChangeType(value);
        //}
        //interface IInnerType
        //{
        //    object? Value { get; }
        //    object? ChangeType(object? value);
        //}

        private static MethodInfo _defaultMethodInfo;
        private static MethodInfo _changeTypeMethodInfo;
        private static object[] _emptyPrame = new object[0];
        static TypeExtension()
        {
            _defaultMethodInfo = typeof(TypeExtension).GetMethod(nameof(_default), BindingFlags.Static | BindingFlags.NonPublic)!;
            _changeTypeMethodInfo = typeof(TypeExtension).GetMethod(nameof(_changeType), BindingFlags.Static | BindingFlags.NonPublic)!;
        }
        private static T? _default<T>()
        {
            return default(T);
        }
        private static T? _changeType<T>(object? value)
        {
            if (value == null)
                return default;
            return (T)value;
        }
        /// <summary>
        /// 类型的默认值
        /// </summary>
        /// <param name="type">类型</param>
        /// <returns>默认值</returns>
        public static object? Default(this Type type)
        {
            //var inner = (IInnerType)System.Activator.CreateInstance(typeof(InnerType<>).MakeGenericType(type));
            //return inner.Value;
            return _defaultMethodInfo.MakeGenericMethod(type).Invoke(null, _emptyPrame);
        }
        /// <summary>
        /// 改变类型
        /// </summary>
        /// <param name="value">值</param>
        /// <param name="type">目标类型</param>
        /// <returns></returns>
        public static object? ChangeType(this object? value, Type type)
        {
            //var inner = (IInnerType)System.Activator.CreateInstance(typeof(InnerType<>).MakeGenericType(type));
            //return inner.ChangeType(value);
            return _changeTypeMethodInfo.MakeGenericMethod(type).Invoke(null, new object?[] { value });
        }
    }
}
