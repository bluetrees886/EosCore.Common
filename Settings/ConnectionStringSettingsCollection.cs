using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EosCore.Common.Settings
{
    public class ConnectionStringSettingsCollection : IConnectionStringSettingsCollection
    {

        private List<IConnectionStringSettings?> _connextions;
        public ConnectionStringSettingsCollection(ISettingsNode configuration)
        {
            _connextions = new List<IConnectionStringSettings?>();
            foreach (var child in configuration.GetChildren())
            {
                var settings = ConnectionStringSettings.From(child);
                if (settings != null)
                    _connextions.Add(settings);
            }
        }
        public ConnectionStringSettingsCollection()
        {
            _connextions = new List<IConnectionStringSettings?>();
        }

        public IConnectionStringSettings? this[int index]
        {
            get => _connextions[index];
            set => _connextions[index] = value;
        }

        public IConnectionStringSettings? this[string name] => _connextions.FirstOrDefault(s => s?.Name == name);

        public int Count => _connextions.Count;

        public bool IsSynchronized => true;

        public object SyncRoot { get; } = new object();

        public void Add(IConnectionStringSettings settings)
        {
            _connextions.Add(settings);
        }

        public void Clear()
        {
            _connextions.Clear();
        }

        public void CopyTo(Array array, int index)
        {
            _connextions.ToArray().CopyTo(array, index);
        }

        public IEnumerator GetEnumerator()
        {
            return _connextions.GetEnumerator();
        }

        public int IndexOf(IConnectionStringSettings settings)
        {
            return _connextions.IndexOf(settings);
        }

        public void Remove(IConnectionStringSettings settings)
        {
            _connextions.Remove(settings);
        }

        public void Remove(string name)
        {
            _connextions.RemoveAll(s => s != null && s.Name == name);
        }

        public void RemoveAt(int index)
        {
            _connextions.RemoveAt(index);
        }
    }
}
