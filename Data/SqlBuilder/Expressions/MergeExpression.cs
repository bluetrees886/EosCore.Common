using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EosCore.Common.Data.SqlBuilder.Expressions
{
    public class MergeExpression : ConditionalExpression, IOutputsExpression, IPartableExpression
    {
        private List<OutputExpression> _outputs;
        public override IEnumerable<ISqlExpression> ListParts()
        {
            foreach (var item in base.ListParts())
                yield return item;
            if (Source != null)
                yield return Source;
            if (Target != null)
                yield return Target;
            if (MatchedUpdate != null)
                yield return MatchedUpdate;
            if (MatchedDelete != null)
                yield return MatchedDelete;
            if (NotMatched != null)
                yield return NotMatched;
            if (NotMatchedBySourceUpdate != null)
                yield return NotMatchedBySourceUpdate;
            if (NotMatchedBySourceDelete != null)
                yield return NotMatchedBySourceDelete;
        }
        private IEnumerable<ThenExpression?> _conditionalSort(params ThenExpression?[] items)
        {
            return items.OrderByDescending(it => it == null ? -1 : (it.HasCondition ? 1 : 0));
        }
        public override bool IsEmpty => false;
        public override bool IsComplex => true;
        public TableSourceExpression? Target
        {
            get;
            protected set;
        }
        public TopFilter? Top
        {
            get;
            set;
        }
        public SelectStatement Source
        {
            get;
            set;
        }
        public ThenExpression<UpdateExpression>? MatchedUpdate
        {
            get;
            set;
        }
        public ThenExpression? MatchedDelete
        {
            get;
            set;
        }
        public InsertExpression? NotMatched
        {
            get;
            set;
        }
        public ThenExpression<UpdateExpression>? NotMatchedBySourceUpdate
        {
            get;
            set;
        }
        public ThenExpression? NotMatchedBySourceDelete
        {
            get;
            set;
        }
        List<OutputExpression> IOutputsExpression.outputs => _outputs;
        public MergeExpression(TableSourceExpression target, SelectStatement source) : base()
        {
            Target = target;
            Source = source;
            _outputs = new List<OutputExpression>();
        }
    }
}
