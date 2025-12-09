using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EosCore.Common.Data.SqlBuilder.Expressions
{
    public class SysIdentifierExpression : SqlExpression, ISqlConstraintExpression
    {
        private const int _nullId = 0;
        private const int _anyId = 1;
        private const int _emptyId = 2;
        private const int _identityId = 3;
        public int Id { get; private set; }
        public int? Offset { get; set; }
        public ConstraintDirection Direction
        {
            get;
            set;
        }
        public static SysIdentifierExpression Null { get; } = new SysIdentifierExpression(null, _nullId);
        public static SysIdentifierExpression Any(int ? offset = default, ConstraintDirection direction = ConstraintDirection.Source)
        {
            return new SysIdentifierExpression(offset, _anyId, direction);
        }
        public static SysIdentifierExpression None { get; } = new SysIdentifierExpression(null, _emptyId);
        public static SysIdentifierExpression Identity { get; } = new SysIdentifierExpression(null, _identityId);
        public static bool Is(ISqlExpression expression, int id)
        {
            return expression is SysIdentifierExpression sysExp && sysExp.Id == id;
        }
        public static bool IsAny(ISqlExpression expression)
        {
            return Is(expression, _anyId);
        }
        private SysIdentifierExpression(int? offset, int id, ConstraintDirection direction = ConstraintDirection.None)
        {
            Offset = offset;
            Direction = direction;
            Id = id;
        }
    }
}
