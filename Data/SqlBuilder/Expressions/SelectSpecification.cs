using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EosCore.Common.Data.SqlBuilder.Expressions
{
    public class SelectSpecification : ConditionalExpression, ISqlOrderExpression, ISqlGroupExpression, IPartableExpression
    {
        public override IEnumerable<ISqlExpression> ListParts()
        {
            foreach (var item in base.ListParts())
                yield return item;
            foreach (var item in Fields)
                yield return item;
            if (Source != null)
                yield return Source;
            if (Unique != null)
                yield return Unique;
            if (Top != null)
                yield return Top;
            if (Offset != null)
                yield return Offset;
            if (OrderBy != null)
                yield return OrderBy;
            if (GroupBy != null)
                yield return GroupBy;
            if (Into != null)
                yield return Into;
        }
        public override bool IsEmpty => Source.IsNullOrEmpty() && !Fields.Any(f => !f.IsNullOrEmpty());
        public override bool IsComplex => true;
        private SetsExpression _fields = new SetsExpression();
        public void SetField(ISqlExpression field)
        {
            _fields.Clear();
            AddField(field);
        }
        public void SetFields(IEnumerable<ISqlExpression> fields)
        {
            _fields.Clear();
            AddFields(fields);
        }
        public void AddField(ISqlExpression field)
        {
            _fields.AddRange(field.Expand());
        }
        public void AddFields(IEnumerable<ISqlExpression> fields)
        {
            _fields.AddRange(fields.Expand());
        }
        public ISqlExpression? Source
        {
            get;
            set;
        }
        public IEnumerable<ISqlExpression> Fields
        {
            get => _fields;
        }
        public UniqueFilter? Unique
        {
            get;
            set;
        }
        public TopFilter? Top
        {
            get;
            set;
        }
        public OffsetFilter? Offset
        {
            get;
            set;
        }
        public OrderByExpression? OrderBy { get; set; }
        public GroupByExpression? GroupBy { get; set; }
        public IdentifierExpression? Into
        {
            get;
            protected set;
        }
        public SelectSpecification(ISqlExpression? source, IdentifierExpression? into = default, params ISqlExpression[] fields)
            : base()
        {
            Source = source;
            Into = into;
            _fields.AddRange(fields);
        }
        public SelectSpecification(SelectSpecification specification)
            : base()
        {
            Source = specification.Source;
            Into = specification.Into;
            _fields.AddRange(specification.Fields);
            GroupBy = specification.GroupBy;
            OrderBy = specification.OrderBy;
            Offset = specification.Offset;
            Top = specification.Top;
            Unique = specification.Unique;
            this.AddCondition(specification.Condition);
        }
    }
}
