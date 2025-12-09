using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EosCore.Common.Data.SqlBuilder.Expressions
{
    public class ConditionalExpression : SqlExpression, ISqlConditionalExpression, IPartableExpression
    {
        public virtual IEnumerable<ISqlExpression> ListParts()
        {
            if (Condition != null)
                yield return Condition;
        }
        public override bool IsEmpty => Condition.IsNullOrEmpty();
        public BinaryExpression? Condition
        {
            get;
            set;
        }
        //public void AddCondition(BinaryExpression? condition, SqlOperator sqlOperator = SqlOperator.And)
        //{
        //    if (condition != null)
        //    {
        //        if (Condition == null)
        //        {
        //            Condition = condition;
        //        }
        //        else
        //        {
        //            if (condition.Left == null)
        //            {
        //                condition.Left = Condition;
        //                Condition = condition;
        //            }
        //            else if (condition.Right == null)
        //            {
        //                condition.Right = Condition;
        //                Condition = condition;
        //            }
        //            else
        //            {
        //                Condition = new BinaryExpression(Condition, condition, sqlOperator);
        //            }
        //        }
        //    }
        //}
    }
}
