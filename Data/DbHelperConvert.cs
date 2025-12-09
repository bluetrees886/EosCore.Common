using EosCore.Common.Dynamic;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EosCore.Common.Data
{
    public static partial class DbHelper
    {
        private static string _defaultCollumnConvert(string name)
        {
            return name;
        }
        private static object? _defaultValueConvert(string name, object? value)
        {
            return value;
        }
        private static DateTimeOffset _dateTimeToDateTimeOffset(DateTime value)
            => new DateTimeOffset(value);
        private static DateTime _dateTimeOffsetToDateTime(DateTimeOffset value)
            => value.DateTime;
        private static DateOnly _dateTimeToDateOnly(DateTime value)
            => DateOnly.FromDateTime(value);
        private static TimeOnly _dateTimeToTimeOnly(DateTime value)
            => TimeOnly.FromDateTime(value);
        private static DateTimeOffset _toToDateTimeOffset(object value)
            => _dateTimeToDateTimeOffset((DateTime)value);
        private static DateTime _toToDateTime(object value)
            => _dateTimeOffsetToDateTime((DateTimeOffset)value);
        private static DateOnly _toToDateOnly(object value)
            => _dateTimeToDateOnly((DateTime)value);
        private static TimeOnly _toToTimeOnly(object value)
            => _dateTimeToTimeOnly((DateTime)value);
        public static object? Convert(object? value, Type type)
        {
            if (value != null)
            {
                if (type.IsAssignableFrom(value.GetType()))
                    return value;

                Type? uType;
                if ((uType = Nullable.GetUnderlyingType(type)) != null)
                    return Convert(value, uType).ChangeType(type);
                try
                {
                    return System.Convert.ChangeType(value, type);
                }
                catch
                {

                }
                try
                {
                    var str = value.ToString();
                    if (str != null)
                        return System.Convert.ChangeType(str, type);
                }
                catch
                {

                }
                var vType = value.GetType();
                if (vType == typeof(DateTime))
                {
                    if (type == typeof(DateTimeOffset))
                        return _toToDateTimeOffset(value);
                    else if (type == typeof(DateOnly))
                        return _toToDateOnly(value);
                    else if (type == typeof(TimeOnly))
                        return _toToTimeOnly(value);
                }
                else if (vType == typeof(DateTimeOffset))
                {
                    if (type == typeof(DateTime))
                        return _toToDateTime(value);
                    else if (type == typeof(DateOnly))
                        return _dateTimeToDateOnly(_toToDateTime(value));
                    else if (type == typeof(TimeOnly))
                        return _dateTimeToTimeOnly(_toToDateTime(value));
                }
                return value.ChangeType(type);
            }
            return type.Default();
        }
        public static T? Convert<T>(object? value, T? defaultValue = default)
        {
            var type = typeof(T);
            if (value != null)
            {
                if (type.IsAssignableFrom(value.GetType()))
                    return (T)value;

                Type? utype;
                if ((utype = Nullable.GetUnderlyingType(type)) != null)
                {
                    var obj = Convert(value, utype);
                    if (obj != null)
                        return (T)obj;
                    return defaultValue;
                }
                try
                {
                    return (T)System.Convert.ChangeType(value, type);
                }
                catch
                {

                }
                try
                {
                    var str = value.ToString();
                    if (str != null)
                        return (T)System.Convert.ChangeType(str, type);
                }
                catch
                {

                }
                return (T)value;
            }
            return defaultValue;
        }
    }
}
