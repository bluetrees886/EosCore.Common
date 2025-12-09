using EosCore.Common.Data.SqlBuilder.Expressions;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EosCore.Common.Data.Mapping
{
    public class ObjectColumnMapping : IColumnMapping
    {
        private Func<object?> _getAutoValue;
        private object? _defaultValue;
        private object? _getSelfDefaultValue()
        {
            return _defaultValue;
        }
        private object? _getSelfAutoValue()
        {
            return default;
        }
        private Func<object?> _getDefaultValue;
        /// <summary>
        /// 数据字段名
        /// </summary>
        public string DataName { get; set; }
        /// <summary>
        /// 是否只读
        /// </summary>
        public bool IsReadOnly { get; set; }
        /// <summary>
        /// 是否可空
        /// </summary>
        public bool IsNullable { get; set; }
        /// <summary>
        /// 是否主键
        /// </summary>
        public bool IsPrimaryKey { get; set; }
        /// <summary>
        /// 是否唯一
        /// </summary>
        public bool IsUnique { get; set; }
        /// <summary>
        /// 是否计算列
        /// </summary>
        public bool IsComputed { get; set; }
        /// <summary>
        /// 默认值
        /// </summary>
        public object? DefaultValue
        {
            get => _getDefaultValue();
            set
            {
                _defaultValue = value;
            }
        }
        /// <summary>
        /// 自动产生的值
        /// </summary>
        public object? AutoValue { get => _getAutoValue(); }
        /// <summary>
        /// 对象名
        /// </summary>
        public string Name { get; set; }
        /// <summary>
        /// 数据库字段类型
        /// </summary>
        public string? DbType { get; set; }
        /// <summary>
        /// 是否标识符，标识符通常是自增列构成，只读且通常作为主键使用，通常一个表只能存在一个标识符字段
        /// </summary>
        public bool IsIdentity { get; set; }

        public ObjectColumnMapping(string name, string? dataName = default, bool isIdentity = false, Func<object?>? autoValue = null, Func<object?>? defaultValue = null)
        {
            Name = name;
            DataName = dataName ?? name;
            IsIdentity = isIdentity;
            IsPrimaryKey = IsComputed = IsReadOnly = isIdentity || false;

            _defaultValue = default;
            _getAutoValue = autoValue ?? _getSelfAutoValue;
            _getDefaultValue = defaultValue ?? _getSelfDefaultValue;
        }
        public static ObjectColumnMapping New(string name, string? dataName = default, bool isIdentity = false, Func<object?>? autoValue = null, Func<object?>? defaultValue = null)
        {
            return new ObjectColumnMapping(name, dataName, isIdentity, autoValue, defaultValue);
        }
        public static ObjectColumnMapping NewIdentity(string name, string? dataName = default, string dbType = SqlExpressionDbTypes.BigInt)
        {
            return new ObjectColumnMapping(name, dataName, true);
        }
    }
}
