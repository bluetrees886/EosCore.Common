using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EosCore.Common.Data.SqlBuilder
{
    public interface ISqlBuilderContext
    {
        int Length { get; }
        int Index { get; }
        string GetSourceOffsetName(int offset);
        string GetTargeOffsetName(int offset);
        string CurrentSourceName { get; }
        string CurrentTargetName { get; }
        string PrevSourceName { get; }
        string PrevTargetName { get; }
        SqlBuilderParameter CreateNullValueParameter();
        SqlBuilderParameter CreateParameter();
        IEnumerable<SqlBuilderParameter> CreateParameter(object? value);
        void AddShareParameter(Func<SqlBuilderParameter> parameter);
        void Append(string? value);
        bool Next(string end = "");
        void Reset();
        IEnumerable<ISqlCommand> GetSqlList(IDbProviderFactory factory);
        IEnumerable<ISqlCommand> GetSqlList(IDbConnection conn);
        string PushSourceName();
        string PushSourceName(string name);
        string PopSourceName();
        string PushTargetName();
        string PushTargetName(string name);
        string PopTargetName();
        void NotSupported(string message);
    }
}
