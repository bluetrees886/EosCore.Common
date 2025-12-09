using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EosCore.Common.Data.SqlBuilder.Expressions
{
    public enum SqlOperator
    {
        None = 0,
        Join = 1,
        LeftJoin = 2,
        RightJoin = 3,
        FullJoin = 4,
        CrossJoin = 5,
        And = 6,
        Or = 7,
        Equal = 8,
        Greater = 9,
        Less = 10,
        GreaterEqual = 11,
        LessEqual = 12,
        In = 13,
        Like = 14,
        NotEqual = 15,
        NotIn = 16,
        NotLike = 17,
        Is = 18,
        NotIs = 19,
        Assign = 20,
        Add = 21,
        Subtract = 22,
        Multiply = 23,
        Divide = 24,
        Modulo = 25,
        ExclusiveOr = 26,
        Negate = 27,
        Not = 28,
        Lower = 29,
        Upper = 30,
        Count = 31,
        Min = 32,
        Max = 33,
        Sum = 34,
        Avg= 35,
    }
}
