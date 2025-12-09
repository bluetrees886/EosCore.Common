using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EosCore.Common.Data.SqlBuilder.Expressions
{
    public class FuncExpression : IdentifierExpression, IPartableExpression
    {
        private SetsExpression _parameters = new SetsExpression();

        public IEnumerable<ISqlExpression> ListParts()
        {
            return ((IPartableExpression)_parameters).ListParts();
        }
        public IEnumerable<ISqlExpression> Parameters
        {
            get
            {
                return _parameters;
            }
        }
        public FuncExpression Parameter(params ISqlExpression[] paras)
        {
            _parameters.AddRange(paras);
            return this;
        }

        public FuncExpression(string name, params ISqlExpression[] paras) : base(name, ConstraintDirection.Source)
        {
            _parameters.AddRange(paras);
        }
    }
}
