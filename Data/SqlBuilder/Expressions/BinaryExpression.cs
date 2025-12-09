using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EosCore.Common.Data.SqlBuilder.Expressions
{
    public class BinaryExpression : SqlExpression, IPartableExpression
    {
        public virtual IEnumerable<ISqlExpression> ListParts()
        {
            if (Left != null)
                yield return Left;
            if (Right != null)
                yield return Right;
        }
        public override bool IsComplex => Left != null && Right != null;

        public SqlOperator? SqlOperator
        {
            get;
            set;
        }
        public string? Operator
        {
            get;
            set;
        }
        public string? OperatorPrefix
        {
            get;
            set;
        }
        public string? OperatorSuffix
        {
            get;
            set;
        }
        public ISqlExpression? Left
        {
            get;
            protected internal set;
        }
        public ISqlExpression? Right
        {
            get;
            protected internal set;
        }
        public BinaryExpression(ISqlExpression? left, ISqlExpression? right, SqlOperator op) 
            : this(left, right, null, null, null)
        {
            SqlOperator = op;
        }
        public BinaryExpression(ISqlExpression? left, ISqlExpression? right, string? op, string? opPrefix, string? opSuffix) : base()
        {
            Left = left;
            Right = right;
            Operator = op;
            OperatorPrefix = opPrefix;
            OperatorSuffix = opSuffix;
        }
    }
}
