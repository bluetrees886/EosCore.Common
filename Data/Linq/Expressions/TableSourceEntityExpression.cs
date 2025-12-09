using EosCore.Common.Data.Mapping;
using EosCore.Common.Data.SqlBuilder.Expressions;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EosCore.Common.Data.Linq.Expressions
{
    internal class TableSourceEntityExpression
        : ProxyExpression<ISqlExpression>, IEntityMapping
    {
        private IEntityMapping _entityMapping;
        public TableSourceEntityExpression(ISqlExpression expression, IEntityMapping entityMapping)
            : base(expression)
        {
            _entityMapping = entityMapping;
        }

        public string FullDataName => _entityMapping.FullDataName;
        //public IEnumerable<ForeignKey> ForeignKeys => _entityMapping.ForeignKeys;
        public IEnumerable<string> PrimaryKeys => _entityMapping.PrimaryKeys;
        public IEnumerable<string> ComputedColumns => _entityMapping.ComputedColumns;
        public string DataName => _entityMapping.DataName;
        public string? DataSchema => _entityMapping.DataSchema;
        public IColumnMapping GetColumn(string name) => _entityMapping.GetColumn(name);
        public IEnumerable<string> GetForeignKeys(string mainName) => _entityMapping.GetForeignKeys(mainName);
    }
}
