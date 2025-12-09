using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EosCore.Common.Data.Mapping
{
    public interface IEntityMapping
    {
        /// <summary>
        /// 完整数据库名称
        /// </summary>
        string FullDataName { get; }
        /// <summary>
        /// 数据库名称
        /// </summary>
        string DataName { get; }
        /// <summary>
        /// 数据库schema
        /// </summary>
        string? DataSchema {  get; }
        /// <summary>
        /// 主键
        /// </summary>
        IEnumerable<string> PrimaryKeys { get; }
        /// <summary>
        /// 计算列
        /// </summary>
        IEnumerable<string> ComputedColumns { get; }
        ///// <summary>
        ///// 所有的外键
        ///// </summary>
        //IEnumerable<ForeignKey> ForeignKeys { get; }
        /// <summary>
        /// 获取对某个主表的外键
        /// </summary>
        /// <param name="mainName">主表名称</param>
        /// <returns>外键名称</returns>
        IEnumerable<string> GetForeignKeys(string mainName);
        /// <summary>
        /// 获取字段
        /// </summary>
        /// <param name="name">字段名称</param>
        /// <returns>字段</returns>
        IColumnMapping GetColumn(string name);
    }
}
