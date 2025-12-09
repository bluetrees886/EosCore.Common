using EosCore.Common.Data.SqlBuilder.Expressions;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Xml;

namespace EosCore.Common.Data.SqlBuilder.Base
{
    internal class SelectSpecificationBuilder<T> : SqlBuilder<T>, ISqlBuilder
        where T : SelectSpecification
    {
        public SelectSpecificationBuilder(ISqlBuilderProvider provider) : base(provider) { }

        protected override void doBuildSql(T expression, ISqlBuilderContext context)
        {
            var name = context.CurrentSourceName;
            context.Append("SELECT");
            makeFragmentsText(context, " ", expression.Unique);
            context.Append(" ");
            makeItemsText(context, expression.Fields, SysIdentifierExpression.Any());
            makeFragmentsText(context, " INTO ", expression.Into);
            if (!expression.Source.IsNullOrEmpty())
            {
                context.Append(" FROM ");
                //如Source是复杂类型则需要自己处理别名
                if (makeParenthesize(context, expression.Source) && !string.IsNullOrEmpty(name))
                {
                    context.Append(" AS ");
                    context.Append(brackets(name));
                }
            }
            makeFragmentsText(context, " WHERE ", expression.Condition);
            makeFragmentsText(context, " ", expression.GroupBy, expression.OrderBy, expression.Top, expression.Offset);
        }
    }
    internal class SelectSpecificationBuilder : SelectSpecificationBuilder<SelectSpecification>, ISqlBuilder
    {
        public SelectSpecificationBuilder(ISqlBuilderProvider provider) : base(provider) { }
    }
}
