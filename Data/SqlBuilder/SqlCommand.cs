using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EosCore.Common.Data.SqlBuilder
{
    public class SqlCommand : ISqlCommand
    {
        public string? Sql { get; set; }
        public IDbDataParameter?[] Parameters { get; set; }
        public SqlCommand() : this(null, Array.Empty<IDbDataParameter>())
        {
        }
        public SqlCommand(string? sql, IDbDataParameter?[] parameters)
        {
            Sql = sql;
            Parameters = parameters;
        }
    }
    public interface ISqlCommand
    {
        string? Sql { get; }
        IDbDataParameter?[] Parameters { get; }
    }
}
