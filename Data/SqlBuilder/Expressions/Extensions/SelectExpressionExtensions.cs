using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EosCore.Common.Data.SqlBuilder.Expressions
{
    public static class SelectExpressionExtensions
    {
        public static SelectExpression Combine(this SelectExpression expression, CombineType type, params SelectExpression[] items)
        {
            var ret = expression;
            foreach (var item in items)
            {
                if (ret.CombineItem == null)
                {
                    ret.CombineItem = item;
                    ret.CombineType = type;
                }
                else
                {
                    ret.CombineItem.Combine(type, item);
                }
            }
            return ret;
        }
        public static SelectExpression Union(this SelectExpression expression, params SelectExpression[] items)
        {
            return Combine(expression, CombineType.Union, items);
        }
        public static SelectExpression UnionAll(this SelectExpression expression, params SelectExpression[] items)
        {
            return Combine(expression, CombineType.UnionAll, items);
        }
        public static SelectExpression Except(this SelectExpression expression, params SelectExpression[] items)
        {
            return Combine(expression, CombineType.Except, items);
        }
        public static SelectExpression Intersect(this SelectExpression expression, params SelectExpression[] items)
        {
            return Combine(expression, CombineType.Intersect, items);
        }
        public static SelectStatement Statement(this SelectExpression expression) => SqlExpression.Statement(expression);
    }
}
