using EosCore.Common.Data.SqlBuilder.Expressions;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EosCore.Common.Data.SqlBuilder.Base
{
    internal class BinaryExpressionBuilder : SqlBuilder<BinaryExpression>, ISqlBuilder
    {
        public BinaryExpressionBuilder(ISqlBuilderProvider provider) : base(provider) { }
        /// <summary>
        /// 处理 (p1 x p2)==true、==false、!=true、!=false
        /// </summary>
        /// <param name="left"></param>
        /// <param name="right"></param>
        /// <param name="sqlOperator"></param>
        /// <param name="context"></param>
        /// <returns></returns>
        private bool _doBuildBooleanCompare(ISqlExpression left, ISqlExpression right, SqlOperator sqlOperator, ISqlBuilderContext context)
        {
            if (left is BinaryExpression && right is ConstExpression boolExp && boolExp.Value != null && boolExp.Value is bool boolValue)
            {
                if (sqlOperator == SqlOperator.Equal)
                {
                    if (boolValue == false)
                    {
                        context.Append(SqlExpression.GetOperatorName(SqlOperator.Not));
                        makeParenthesize(context, left);
                    }
                    else
                    {
                        makeParenthesize(context, left);
                    }
                    return true;
                }
                else if (sqlOperator == SqlOperator.NotEqual)
                {
                    if (boolValue == true)
                    {
                        context.Append(SqlExpression.GetOperatorName(SqlOperator.Not));
                        makeParenthesize(context, left);
                    }
                    else
                    {
                        makeParenthesize(context, left);
                    }
                    return true;
                }
            }
            return false;
        }

        protected override void doBuildSql(BinaryExpression expression, ISqlBuilderContext context)
        {
            var left = expression.Left;
            var right = expression.Right;
            if (left == null)
                makeParenthesize(context, right);
            else if (right == null)
                makeParenthesize(context, left);
            else
            {

                if (!string.IsNullOrWhiteSpace(expression.Operator))
                {
                    makeParenthesize(context, left);
                    context.Append(" ");
                    context.Append(expression.Operator);
                    context.Append(" ");
                    context.Append(expression.OperatorPrefix);
                    makeParenthesize(context, right);
                    context.Append(expression.OperatorSuffix);
                }
                else if (expression.SqlOperator != null)
                {
                    //20251207 lucun some times, change left and right will change expression's meanings, for example, '%' + x + '%'
                    //but must exchange left ant right when SqlOperator is Assign
                    if (expression.SqlOperator == SqlOperator.Assign)
                    {
                        if (left is ConstExpression)
                        {
                            var temp = left;
                            left = right;
                            right = temp;
                        }
                    }
                    var sqlOperator = expression.SqlOperator.Value;
                    if (!_doBuildBooleanCompare(left, right, sqlOperator, context))
                    {
                        makeParenthesize(context, left);
                        context.Append(" ");

                        if (right is ConstExpression constExp && constExp.IsNullable() &&
                                (sqlOperator == SqlOperator.Equal || sqlOperator == SqlOperator.NotEqual))
                        {
                            if (sqlOperator == SqlOperator.Equal)
                            {
                                context.Append(SqlExpression.GetOperatorName(SqlOperator.Is));
                            }
                            else
                            {
                                context.Append(SqlExpression.GetOperatorName(SqlOperator.NotIs));
                            }
                            context.Append(" ");
                            context.Append(NullText);
                        }
                        else
                        {
                            context.Append(SqlExpression.GetOperatorName(sqlOperator));
                            context.Append(" ");
                            context.Append(SqlExpression.GetOperatorPrefix(sqlOperator));
                            makeParenthesize(context, right);
                            context.Append(SqlExpression.GetOperatorSuffix(sqlOperator));
                        }
                    }
                }
                else
                {
                    context.Append(expression.OperatorPrefix);
                    makeParenthesize(context, right);
                    context.Append(expression.OperatorSuffix);
                }
            }
        }
    }
}
