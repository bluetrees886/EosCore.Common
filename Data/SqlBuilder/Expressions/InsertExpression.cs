using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EosCore.Common.Data.SqlBuilder.Expressions
{
    public class InsertExpression : SqlExpression, IOutputsExpression, IAssignValueExpression, IPartableExpression
    {
        private List<OutputExpression> _outputs;
        public override bool IsEmpty => false;
        private ListExpression<BinaryExpression> _assigns = new ListExpression<BinaryExpression>();
        public void SetValue(BinaryExpression expression)
        {
            _assigns.Add(expression);
        }

        public IEnumerable<ISqlExpression> ListParts()
        {
            foreach (var item in _outputs)
                yield return item;
            foreach (var item in _assigns)
                yield return item;
            if (Source != null)
                yield return Source;
            if (Target != null)
                yield return Target;
            if (Top != null)
                yield return Top;
        }

        public IEnumerable<BinaryExpression> Assigns => _assigns;
        public TableSourceExpression? Target
        {
            get;
            set;
        }
        public SelectStatement? Source
        {
            get;
            set;
        }
        public TopFilter? Top
        {
            get;
            set;
        }
        List<OutputExpression> IOutputsExpression.outputs => _outputs;
        public InsertExpression(TableSourceExpression? target = default)
        {
            Target = target;
            _outputs = new List<OutputExpression>();
        }
    }
}
