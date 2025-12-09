using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EosCore.Common.Data.Mapping
{
    public class ObjectEntityMapping : IEntityMapping
    {
        private IEnumerable<IColumnMapping> _predefinedColumns;
        /// <summary>
        /// 外键名称，用来枚举所有的外键
        /// </summary>
        private IEnumerable<string> _foreignKeys;
        /// <summary>
        /// 数据库名字
        /// </summary>
        public virtual string DataName { get; set; }
        /// <summary>
        /// 完整数据库名字，包含Schema
        /// </summary>
        public virtual string FullDataName { get; set; }
        /// <summary>
        /// 主键名称
        /// </summary>
        public virtual IEnumerable<string> PrimaryKeys { get; private set; }
        public virtual IEnumerable<string> ComputedColumns { get; private set; }
        /// <summary>
        /// 数据库Schema
        /// </summary>
        public virtual string? DataSchema { get; set; }
        public virtual IColumnMapping GetColumn(string name)
        {
            IColumnMapping? mapping = null;
            if ((mapping = _predefinedColumns.FirstOrDefault(c => name == c.Name)) != null)
                return mapping;
            else
                return new ObjectColumnMapping(name);
        }
        /// <summary>
        /// 获取链接某个主表的外键
        /// </summary>
        /// <param name="mainName"></param>
        /// <returns></returns>
        public virtual IEnumerable<string> GetForeignKeys(string mainName)
        {
            return _foreignKeys.Select(k => $"{mainName}{k}");
        }
        public ObjectEntityMapping(string scheme, string name, IEnumerable<IColumnMapping> predefinedColumns, params string[] foreignKeys)
        {
            _foreignKeys = foreignKeys;
            _predefinedColumns = predefinedColumns ?? Enumerable.Empty<IColumnMapping>();
            //通过预定义的字段获取主键列表
            PrimaryKeys = _predefinedColumns.Where(c => c.IsPrimaryKey).Select(c => c.Name).ToArray();
            ComputedColumns = _predefinedColumns.Where(c => c.IsComputed).Select(c => c.Name).ToArray();
            DataSchema = scheme;
            DataName = name;
            if (string.IsNullOrEmpty(scheme))
            {
                FullDataName = name;
            }
            else
            {
                FullDataName = $"{scheme}.{name}";
            }
        }
        public ObjectEntityMapping(string scheme, string name) 
            : this(scheme, name, DataMapping.DefaultClolumns, DataMapping.DefaultPrimaryKeys)
        {

        }
        public ObjectEntityMapping(string name) 
            : this("dbo", name, DataMapping.DefaultClolumns, DataMapping.DefaultPrimaryKeys)
        {

        }
    }
}
