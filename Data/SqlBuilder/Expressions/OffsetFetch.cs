using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EosCore.Common.Data.SqlBuilder.Expressions
{
    public class OffsetFetch : SqlExpression
    {
        public ISqlExpression? Count { get; set; }
        public OffsetFetchRowType OffsetRow { get; set; }
        public FetchType Fetch { get; set; }
        public ISqlExpression? FetchCount { get; set; }
        public OffsetFetchRowType FetchRow { get; set; }
    }
    public enum OffsetFetchRowType
    {
        Row = 1,
        Rows = 2
    }
    public enum FetchType
    {
        None = 0,
        First = 1,
        Next = 2,
    }
}
