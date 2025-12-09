using EosCore.Common.Data.SqlBuilder;
using EosCore.Common.Data.SqlBuilder.Expressions;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Linq.Expressions;
using System.Text;
using System.Threading.Tasks;

namespace EosCore.Common.Data.Linq.Expressions
{
    internal abstract class LinqSqlExpression : ISqlExpressionProxy
    {
        public static LinqSqlExpression<T> New<T>(object linq, T sql)
            where T : ISqlExpression
            => new LinqSqlExpression<T>(linq, sql);
        public virtual bool IsEmpty => GetInner().IsEmpty;

        public virtual bool IsComplex => GetInner().IsComplex;
        public abstract ISqlExpression GetInner();

        public virtual IEnumerable<ISqlExpression> ListParts()
        {
            var inner = GetInner();
            if (inner != null)
                yield return inner;
        }
    }
    internal class LinqSqlExpression<T> : LinqSqlExpression
        where T : ISqlExpression
    {
        public object Linq { get; set; }
        public T Sql { get; set; }

        public LinqSqlExpression(object linq, T sql)
        {
            Linq = linq;
            Sql = sql;
        }
        public override ISqlExpression GetInner() => Sql;
        public override string? ToString()
        {
            return $"{Linq}={Sql}";
        }
    }
    internal static class LinqSqlExpressionExtensions
    {
    }
}
