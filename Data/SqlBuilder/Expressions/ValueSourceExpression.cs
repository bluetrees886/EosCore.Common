using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Xml.Linq;

namespace EosCore.Common.Data.SqlBuilder.Expressions
{
    public class ValueSourceExpression : SqlExpression
    {
        public override bool IsEmpty => _isEmpty();
        public override bool IsComplex => false;
        private bool _isEmpty()
        {
            var l0 = Values.GetLength(0);
            var l1 = Values.GetLength(1);
            for (var i = 0; i < l0; i++)
            {
                for (var j = 0; j < l1; j++)
                {
                    if (!Values[i, j].IsEmpty)
                        return false;
                }
            }
            return true;
        }
        private static ISqlExpression[,] _getExpression(object[,] values)
        {
            var l0 = values.GetLength(0);
            var l1 = values.GetLength(1);
            var result = new ISqlExpression[l0, l1];
            for (var i = 0; i < l0; i++)
            {
                for (var j = 0; j < l1; j++)
                {
                    result[i, j] = SqlExpression.Const(values[i, j]);
                }
            }
            return result;
        }
        public ISqlExpression[,] Values { get; set; }
        public IEnumerable<string> Fields { get; set; }
        public ValueSourceExpression(ISqlExpression[,] values, IEnumerable<string> fields)
        {
            Fields = fields;
            Values = values;
        }
        public ValueSourceExpression(object[,] values, params string[] fields)
            : this(_getExpression(values), (IEnumerable<string>)fields)
        {
        }
    }
}
