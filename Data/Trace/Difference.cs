using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EosCore.Common.Data.Trace
{
    public class Difference
    {
        public Snapshot Source { get; private set; }
        public IEnumerable<DifferenceTerm> Modifies { get; set; }
        public IEnumerable<DifferenceTerm> Inserts { get; set; }
        public IEnumerable<DifferenceTerm> Removes { get; set; }
        public IEnumerable<DifferenceTerm> All
        {
            get
            {
                foreach (var difference in Modifies)
                    yield return difference;
                foreach (var difference in Inserts)
                    yield return difference;
                foreach (var difference in Removes)
                    yield return difference;
            }
        }
        public Difference(Snapshot source, IEnumerable<DifferenceTerm> modifies, IEnumerable<DifferenceTerm> inserts, IEnumerable<DifferenceTerm> removes)
        {
            Source = source;
            Modifies = modifies;
            Inserts = inserts;
            Removes = removes;
        }
    }
    public struct DifferenceTerm
    {
        public string Name { get; set; }
        public object? OldValue { get; set; }
        public object? NewValue { get; set; }
    }
}
