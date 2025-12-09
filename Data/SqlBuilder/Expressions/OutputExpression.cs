using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EosCore.Common.Data.SqlBuilder.Expressions
{
    public class OutputExpression : SqlExpression, IPartableExpression
    {
        private ListExpression<NamedExpression> _insertedFields = new ListExpression<NamedExpression>();
        private ListExpression<NamedExpression> _deletedFields = new ListExpression<NamedExpression>();
        public IdentifierExpression? IntoTarget
        {
            get;
            set;
        }
        public IEnumerable<NamedExpression> InsertedFields
        {
            get
            {
                return _insertedFields;
            }
        }
        public IEnumerable<NamedExpression> DeletedFields
        {
            get
            {
                return _deletedFields;
            }
        }
        public void AddInserts(IEnumerable<NamedExpression> items)
        {
            _insertedFields.AddRange(items);
        }
        public void AddDeleteds(IEnumerable<NamedExpression> items)
        {
            _deletedFields.AddRange(items);
        }

        public virtual IEnumerable<ISqlExpression> ListParts()
        {
            if (IntoTarget != null)
                yield return IntoTarget;
            if (InsertedFields != null)
            {
                foreach (var item in InsertedFields)
                    yield return item;
            }
            if (DeletedFields != null)
            {
                foreach (var item in DeletedFields)
                    yield return item;
            }
        }

        public OutputExpression() : base()
        {

        }
    }
}
