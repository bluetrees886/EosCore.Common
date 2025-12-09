using EosCore.Common.Data.SqlBuilder.Base;
using EosCore.Common.Data.SqlBuilder.Expressions;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading.Tasks;

namespace EosCore.Common.Data.SqlBuilder.SqlServer
{
    internal class OffsetFetchBuilder : SqlBuilder<OffsetFetch>, ISqlBuilder
    {
        private static string _getRowTypeName(OffsetFetchRowType rowType)
        {
            switch (rowType)
            {
                case OffsetFetchRowType.Row:
                    return "ROW";
                case OffsetFetchRowType.Rows:
                    return "ROWS";
            }
            return string.Empty;
        }
        protected override void doBuildSql(OffsetFetch expression, ISqlBuilderContext context)
        {
            context.Append("OFFSET ");
            if (!expression.Count.IsNullOrEmpty())
                Dispatch(expression.Count, context);
            else
                context.Append(" 0");
            context.Append(" ");
            context.Append(_getRowTypeName(expression.OffsetRow));
            if (expression.Fetch != FetchType.None && !expression.FetchCount.IsNullOrEmpty())
            {
                if (expression.Fetch == FetchType.Next)
                {
                    context.Append(" FETCH NEXT ");
                }
                else if (expression.Fetch == FetchType.First)
                {
                    context.Append(" FETCH FIRST ");
                }
                if (!expression.FetchCount.IsNullOrEmpty())
                    Dispatch(expression.FetchCount, context);
                //else
                //    context.Append(" 0");
                context.Append(" ");
                context.Append(_getRowTypeName(expression.FetchRow));
                context.Append(" ONLY");
            }
        }
        public OffsetFetchBuilder(ISqlBuilderProvider provider) : base(provider)
        {

        }
    }
}
