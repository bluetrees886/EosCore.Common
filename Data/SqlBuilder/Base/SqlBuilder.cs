using System;
using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using EosCore.Common.Data.SqlBuilder.Expressions;

namespace EosCore.Common.Data.SqlBuilder.Base
{
    public abstract class SqlBuilder : ISqlBuilder
    {
        public virtual string NullText { get => Provider.NullText; }
        public virtual string AnyText { get => Provider.AnyText; }
        internal protected virtual ISqlBuilderProvider Provider { get; private set; }
        internal protected virtual void Dispatch(ISqlExpression expression, ISqlBuilderContext context)
        {
            Provider.GetBuilder(expression.GetType()).BuildSql(expression, context);
        }
        internal protected bool makeParenthesize(ISqlBuilderContext context, ISqlExpression? expression)
        {
            if (expression != null)
            {
                if (expression.IsComplex)
                {
                    context.Append("(");
                    Dispatch(expression, context);
                    context.Append(")");
                    return true;
                }
                else
                {
                    Dispatch(expression, context);
                }
            }
            return false;
        }
        internal protected bool makeItemsText(ISqlBuilderContext context, IEnumerable<ISqlExpression?> items, ISqlExpression? defaultItem = default, string split = ",")
            => makeItemsText(context, string.Empty, items, defaultItem, split);
        internal protected bool makeItemsText(ISqlBuilderContext context, string prefix, IEnumerable<ISqlExpression?> items, ISqlExpression? defaultItem = default, string split = ",")
        {
            var fs = items.Where(f => !f.IsNullOrEmpty());
            ISqlExpression? item;
            if ((item = fs.FirstOrDefault()) != null)
            {
                context.Append(prefix);
                Dispatch(item, context);
                foreach (var it in fs.Skip(1))
                {
                    context.Append(split);
                    Dispatch(it!, context);
                }
                return true;
            }
            else if (defaultItem != null)
            {
                context.Append(prefix);
                Dispatch(defaultItem, context);
                return true;
            }
            return false;
        }
        internal protected virtual bool makeFragmentsText(ISqlBuilderContext context, string prefix, params ISqlExpression?[] fragments)
          => makeFullFragmentsText(context, prefix, string.Empty, " ", fragments);
        internal protected virtual bool makeFullFragmentsText(ISqlBuilderContext context, string prefix, string suffix, string splitor, params ISqlExpression?[] fragments)
        {
            ISqlExpression[] fs = new ISqlExpression[fragments.Length];
            int len = 0;
            foreach (var f in fragments)
            {
                if (!f.IsNullOrEmpty())
                    fs[len++] = f;
            }
            if (len > 0)
            {
                ISqlExpression item = fs[0];
                context.Append(prefix);
                Dispatch(item, context);
                for (var i = 1; i < len; i++)
                {
                    context.Append(splitor);
                    item = fs[i];
                    Dispatch(item, context);
                }
                context.Append(suffix);
                return true;
            }
            return false;
        }
        public SqlBuilder(ISqlBuilderProvider provider)
        {
            Provider = provider;
        }
        private static string _singleBbrackets(string value, string initialBracket, string closingBracket)
        {
            if (!string.IsNullOrEmpty(value) && (!value.StartsWith(initialBracket) || !value.EndsWith(closingBracket)))
            {
                return $"{initialBracket}{value}{closingBracket}";
            }
            return value;
        }
        [return: NotNullIfNotNull(nameof(value))]
        internal protected string? brackets(string? value)
        {
            if (!string.IsNullOrEmpty(value))
            {
                var ret = string.Join(".", value.Split('.').Select(v => _singleBbrackets(v, Provider.InitialBracket, Provider.ClosingBracket)));
                return ret;
            }
            return value;
        }

        public abstract void BuildSql(ISqlExpression expression, ISqlBuilderContext context);
    }
    public abstract class SqlBuilder<T> : SqlBuilder, ISqlBuilder
        where T : ISqlExpression
    {
        protected abstract void doBuildSql(T expression, ISqlBuilderContext context);
        public override void BuildSql(ISqlExpression expression, ISqlBuilderContext context)
        {
            doBuildSql((T)expression, context);
        }
        public SqlBuilder(ISqlBuilderProvider provider) : base(provider) { }
    }
}
