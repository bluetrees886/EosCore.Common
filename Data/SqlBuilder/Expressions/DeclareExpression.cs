using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EosCore.Common.Data.SqlBuilder.Expressions
{
    public class DeclareExpression : SqlExpression, IPartableExpression
    {
        public virtual IEnumerable<ISqlExpression> ListParts()
        {
            if (Value != null)
                yield return Value;
        }
        public string Name { get; set; }
        public string DbType { get; set; }
        public ISqlExpression? Value { get; set; }
        public DeclareExpression(string name, string dbType, ISqlExpression? value)
        {
            Name = name;
            DbType = dbType;
            Value = value;
        }
        public DeclareExpression(string name, string dbType) : this(name, dbType, default)
        {
        }
    }
}
