using EosCore.Common.Data.SqlBuilder.Expressions;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EosCore.Common.Data.Mapping
{
    public class PredefinedColumn : ObjectColumnMapping, IColumnMapping
    {
        /// <summary>
        /// 默认主键列
        /// </summary>
        public static PredefinedColumn IdSmall { get; } = new PredefinedColumn("Id", "SMALLINT", true, true, true);
        /// <summary>
        /// 默认非自增主键列
        /// </summary>
        public static PredefinedColumn IdExtensionSmall { get; } = new PredefinedColumn("Id", "SMALLINT", false, true, false);
        /// <summary>
        /// 默认主键列
        /// </summary>
        public static PredefinedColumn Id { get; } = new PredefinedColumn("Id", SqlExpressionDbTypes.Int, true, true, true);
        /// <summary>
        /// 默认非自增主键列
        /// </summary>
        public static PredefinedColumn IdExtension { get; } = new PredefinedColumn("Id", SqlExpressionDbTypes.Int, false, true, false);
        /// <summary>
        /// 默认主键列
        /// </summary>
        public static PredefinedColumn IdBig { get; } = new PredefinedColumn("Id", SqlExpressionDbTypes.BigInt, true, true, true);
        /// <summary>
        /// 默认非自增主键列
        /// </summary>
        public static PredefinedColumn IdExtensionBig { get; } = new PredefinedColumn("Id", SqlExpressionDbTypes.BigInt, false, true, false);
        public static PredefinedColumn LastModifyTime { get; } = new PredefinedColumn("LastModifyTime", SqlExpressionDbTypes.DateTime, false, false, false, () => DateTime.Now);
        public static PredefinedColumn LastModifyTime2 { get; } = new PredefinedColumn("LastModifyTime", SqlExpressionDbTypes.DateTimeOffset, false, false, false, () => DateTimeOffset.Now);
        public static PredefinedColumn LastModifyBy { get; } = new PredefinedColumn("LastModifyBy", SqlExpressionDbTypes.Int, false, false, false, () => DataSession.Current.DataSessionContext.UserId);
        public static PredefinedColumn LastModifyByBig { get; } = new PredefinedColumn("LastModifyBy", SqlExpressionDbTypes.BigInt, false, false, false, () => DataSession.Current.DataSessionContext.UserId);
        public static PredefinedColumn CreateTime { get; } = new PredefinedColumn("LastModifyTime", SqlExpressionDbTypes.DateTime, false, false, false, default, () => DateTime.Now);
        public static PredefinedColumn CreateTime2 { get; } = new PredefinedColumn("LastModifyTime", SqlExpressionDbTypes.DateTimeOffset, false, false, false, default, () => DateTimeOffset.Now);
        public static PredefinedColumn CreateBy { get; } = new PredefinedColumn("CreateBy", SqlExpressionDbTypes.Int, false, false, false, default, () => DataSession.Current.DataSessionContext.UserId);
        public static PredefinedColumn CreateByBig { get; } = new PredefinedColumn("CreateBy", SqlExpressionDbTypes.BigInt, false, false, false, default, () => DataSession.Current.DataSessionContext.UserId);
        public PredefinedColumn(string name, string dbType, bool isIdentity = true, bool isPrimaryKey = true, bool isReadOnly = true, Func<object?>? autoValue = null, Func<object?>? defaultValue = null)
            : base(name, name, isIdentity, autoValue, defaultValue)
        {
            DbType = dbType;
            IsComputed = false;
            IsNullable = false;
            IsPrimaryKey = isPrimaryKey;
            IsUnique = false;
            IsReadOnly = isReadOnly;
        }
    }
}
