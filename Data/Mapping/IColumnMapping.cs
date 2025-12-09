using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EosCore.Common.Data.Mapping
{
    public interface IColumnMapping
    {
        /// <summary>
        /// 名称
        /// </summary>
        string Name { get; }
        /// <summary>
        /// 数据名称，字段名
        /// </summary>
        string DataName { get; }
        /// <summary>
        /// 数据类型
        /// </summary>
        string? DbType { get; }
        /// <summary>
        /// 只读
        /// </summary>
        bool IsReadOnly { get; }
        /// <summary>
        /// 可为空
        /// </summary>
        bool IsNullable { get; }
        /// <summary>
        /// 是否主键
        /// </summary>
        bool IsPrimaryKey { get; }
        /// <summary>
        /// 是否值唯一
        /// </summary>
        bool IsUnique { get; }
        /// <summary>
        /// 是否计算列
        /// </summary>
        bool IsComputed { get; }
        /// <summary>
        /// 是否标识列，通常为自增列
        /// </summary>
        bool IsIdentity { get; }
        /// <summary>
        /// 默认值
        /// </summary>
        object? DefaultValue { get; }
        /// <summary>
        /// 自动更新的值，每次更新都可自动产生
        /// </summary>
        object? AutoValue { get; }
    }
}
