using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EosCore.Common.Settings
{
    public interface IConnectionStringSettingsCollection : ICollection, IEnumerable
    {
        IConnectionStringSettings? this[int index] { get; set; }
        IConnectionStringSettings? this[string name] { get; }
        void Add(IConnectionStringSettings settings);
        void Clear();
        int IndexOf(IConnectionStringSettings settings);
        void Remove(IConnectionStringSettings settings);
        void Remove(string name);
        void RemoveAt(int index);
    }
}
