using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EosCore.Common.Data.Mapping
{
    public class DataMapping
    {
        public static readonly string[] DefaultPrimaryKeys = new[] { "Id" };
        public static readonly IColumnMapping[] DefaultClolumns = new[] { (IColumnMapping)PredefinedColumn.Id };
        public static readonly IColumnMapping[] DefaultExtensionClolumns = new[] { (IColumnMapping)PredefinedColumn.IdExtension };
        public static readonly IColumnMapping[] DefaultBigClolumns = new[] { (IColumnMapping)PredefinedColumn.IdBig };
        public static readonly IColumnMapping[] DefaultExtensionBigClolumns = new[] { (IColumnMapping)PredefinedColumn.IdExtensionBig };
        public static readonly IColumnMapping[] DefaultSmallClolumns = new[] { (IColumnMapping)PredefinedColumn.IdSmall };
        public static readonly IColumnMapping[] DefaultExtensionSmallClolumns = new[] { (IColumnMapping)PredefinedColumn.IdExtensionSmall };
        public static IDataMapping Custome(IDictionary<string, IEntityMapping> items) => new CustomeDataMapping(items);
        public static IDataMapping Custome(params IEntityMapping[] items) => new CustomeDataMapping(items);
        public static IDataMapping Custome(params KeyValuePair<string, IEntityMapping>[] items) => new CustomeDataMapping(items);
        public static IDataMapping Custome(string key, IEntityMapping item) => new CustomeDataMapping(new KeyValuePair<string, IEntityMapping>(key, item));
        public static IDataMapping Object(string schema = "dbo") => new ObjectDataMapping(schema);
    }
}
