using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EosCore.Common.Data.SqlBuilder.Expressions
{
    public class IdentifierExpression : SqlExpression, ISqlConstraintExpression, ISqlNameExpression
    {
        private bool _isEmpty;
        public int? Offset { get; set; }
        public bool IsDirect { get; set; }
        public ConstraintDirection Direction
        {
            get;
            set;
        }
        public override bool IsEmpty => _isEmpty || string.IsNullOrEmpty(Name);
        public string? Name
        {
            get;
            set;
        }
        public IdentifierExpression(string name, ConstraintDirection direction, int? offset = default, bool isDirect = false, bool isEmpty = false)
        {
            Name = name;
            Direction = direction;
            Offset = offset;
            IsDirect = isDirect;
            _isEmpty = isEmpty;
        }
    }
    public enum ConstraintDirection
    {
        None = 0,
        Source = 1,
        Target = 2
    }
}
