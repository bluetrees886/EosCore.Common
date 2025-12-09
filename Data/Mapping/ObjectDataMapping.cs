using EosCore.Common.Data.Trace;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Xml.Linq;

namespace EosCore.Common.Data.Mapping
{
    public class ObjectDataMapping : IDataMapping
    {
        protected string schema;
        protected virtual IEntityMapping createEntityMapping(string name) => new ObjectEntityMapping(schema, name);
        public bool TryGetEntity(Type type, out IEntityMapping entityMapping)
        {
            return TryGetEntity(type.Name, out entityMapping);
        }
        public bool TryGetEntity(string name, out IEntityMapping entityMapping)
        {
            entityMapping = createEntityMapping(name);
            return true;
        }
        public ObjectDataMapping(string schema)
        {
            this.schema = schema;
        }
        public ObjectDataMapping() : this("dbo")
        {
        }
        public static ObjectDataMapping Default { get; } = new ObjectDataMapping();
    }
}
