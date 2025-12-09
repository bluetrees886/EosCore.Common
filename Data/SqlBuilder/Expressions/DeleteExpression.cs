using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EosCore.Common.Data.SqlBuilder.Expressions
{
    public class DeleteExpression : ConditionalExpression, IOutputsExpression, IPartableExpression
    {
        public override IEnumerable<ISqlExpression> ListParts()
        {
            foreach (var part in base.ListParts())
                yield return part;
            if (_outputs != null)
            {
                foreach (var output in _outputs)
                {
                    yield return output;
                }
            }
            if (Target != null)
                yield return Target;
            if (Top != null)
                yield return Top;
        }
        private List<OutputExpression> _outputs;
        public TableSourceExpression? Target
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

        public DeleteExpression(TableSourceExpression? target)
        {
            Target = target;
            _outputs = new List<OutputExpression>();
        }
    }
}