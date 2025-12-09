using EosCore.Common.Settings;
using System;
using System.Collections;
using System.Collections.Generic;
using System.ComponentModel.Design;
using System.Configuration;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EosCore.Common.Data
{
    public class ConnectionStringList : IEnumerable<IConnectionStringSettings>
    {
        private object _connectionStringSettingsLocker = new object();
        private IConnectionStringSettingsCollection _connectionStringSettings;
        public ConnectionStringList()
            : this((IConnectionStringSettingsCollection?)null)
        {
        }
        public ConnectionStringList(IConnectionStringSettingsCollection? connectionStringSettings)
        {
            _connectionStringSettings = connectionStringSettings ?? Configurations.Instance.CreateConnectionStringsCollection();
        }

        public ConnectionStringList(IEnumerable<IConnectionStringSettings>? connectionStringSettings)
        {
            _connectionStringSettings = Configurations.Instance.CreateConnectionStringsCollection();
            if (connectionStringSettings != null)
            {
                HashSet<string> names = new HashSet<string>();
                foreach (var item in connectionStringSettings.Reverse())
                {
                    if (item != null && item.Name != null)
                    {
                        if (!names.Contains(item.Name))
                        {
                            names.Add(item.Name);
                            _connectionStringSettings.Add(item);
                        }
                    }
                }
            }
        }
        //
        // 摘要:
        //     Gets or sets the System.Configuration.ConnectionStringSettings object with the
        //     specified name in the collection.
        //
        // 参数:
        //   name:
        //     The name of a System.Configuration.ConnectionStringSettings object in the collection.
        //
        // 返回结果:
        //     The System.Configuration.ConnectionStringSettings object with the specified name;
        //     otherwise, null.
        public IConnectionStringSettings? this[string name]
        {
            get
            {
                lock (_connectionStringSettingsLocker)
                {
                    return _connectionStringSettings?[name];
                }
            }
        }
        //
        // 摘要:
        //     Gets or sets the connection string at the specified index in the collection.
        //
        // 参数:
        //   index:
        //     The index of a System.Configuration.ConnectionStringSettings object in the collection.
        //
        // 返回结果:
        //     The System.Configuration.ConnectionStringSettings object at the specified index.
        public IConnectionStringSettings? this[int index]
        {
            get
            {
                lock (_connectionStringSettingsLocker)
                {
                    return _connectionStringSettings[index];
                }
            }
            set
            {
                lock (_connectionStringSettingsLocker)
                {
                    _connectionStringSettings[index] = value;
                }
            }
        }
        //
        // 摘要:
        //     Gets the number of elements in the collection.
        //
        // 返回结果:
        //     The number of elements in the collection.
        public int Count
        {
            get
            {
                lock (_connectionStringSettingsLocker)
                {
                    return _connectionStringSettings.Count;
                }
            }
        }
        //
        // 摘要:
        //     Adds a System.Configuration.ConnectionStringSettings object to the collection.
        //
        // 参数:
        //   settings:
        //     A System.Configuration.ConnectionStringSettings object to add to the collection.
        public void Add(IConnectionStringSettings settings)
        {
            lock (_connectionStringSettingsLocker)
            {
                _connectionStringSettings.Add(settings);
            }
        }
        public void Set(IConnectionStringSettings settings)
        {
            if (settings.Name != null)
            {
                lock (_connectionStringSettingsLocker)
                {
                    _connectionStringSettings.Remove(settings.Name);
                    _connectionStringSettings.Add(settings);
                }
            }
        }
        //
        // 摘要:
        //     Removes all the System.Configuration.ConnectionStringSettings objects from the
        //     collection.
        public void Clear()
        {
            lock (_connectionStringSettingsLocker)
            {
                _connectionStringSettings.Clear();
            }
        }
        //
        // 摘要:
        //     Returns the collection index of the passed System.Configuration.ConnectionStringSettings
        //     object.
        //
        // 参数:
        //   settings:
        //     A System.Configuration.ConnectionStringSettings object in the collection.
        //
        // 返回结果:
        //     The collection index of the specified System.Configuration.ConnectionStringSettingsCollection
        //     object.
        public int IndexOf(IConnectionStringSettings settings)
        {
            lock (_connectionStringSettingsLocker)
            {
                return _connectionStringSettings.IndexOf(settings);
            }
        }
        //
        // 摘要:
        //     Removes the specified System.Configuration.ConnectionStringSettings object from
        //     the collection.
        //
        // 参数:
        //   name:
        //     The name of a System.Configuration.ConnectionStringSettings object in the collection.
        public void Remove(string name)
        {
            lock (_connectionStringSettingsLocker)
            {
                _connectionStringSettings.Remove(name);
            }
        }
        //
        // 摘要:
        //     Removes the specified System.Configuration.ConnectionStringSettings object from
        //     the collection.
        //
        // 参数:
        //   settings:
        //     A System.Configuration.ConnectionStringSettings object in the collection.
        public void Remove(IConnectionStringSettings settings)
        {
            lock (_connectionStringSettingsLocker)
            {
                _connectionStringSettings.Remove(settings);
            }
        }
        //
        // 摘要:
        //     Removes the System.Configuration.ConnectionStringSettings object at the specified
        //     index in the collection.
        //
        // 参数:
        //   index:
        //     The index of a System.Configuration.ConnectionStringSettings object in the collection.
        public void RemoveAt(int index)
        {
            lock (_connectionStringSettingsLocker)
            {
                _connectionStringSettings.RemoveAt(index);
            }
        }

        private static IEnumerable<IConnectionStringSettings> _convertToEnumerable(IConnectionStringSettingsCollection sourceList)
        {
            for (int i = 0; i < sourceList.Count; i++)
            {
                var item = sourceList[i];
                if (item != null)
                    yield return item;
            }
        }
        public IEnumerator<IConnectionStringSettings> GetEnumerator()
        {
            lock (_connectionStringSettingsLocker)
            {
                return _convertToEnumerable(_connectionStringSettings).GetEnumerator();
            }
        }

        IEnumerator IEnumerable.GetEnumerator()
        {
            return _connectionStringSettings.GetEnumerator();
        }
    }
}
