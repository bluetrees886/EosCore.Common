using EosCore.Common.App;
using EosCore.Common.Settings;
using EosCore.Common.String;
using System;
using System.Collections;
using System.Collections.Generic;
using System.Configuration;
using System.Data;
using System.Diagnostics.CodeAnalysis;
using System.Linq;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using System.Web;

namespace EosCore.Common.Data
{
    public delegate void OnNewDataSessionDelegate(string sessionName, List<IConnectionStringSettings> sources);
    public delegate void OnRestoreSessionDelegate(DataSession sender, DataSession? restore);
    public delegate void OnConnectionDelegate(DataSession sender, IDbConnection connection);
    public delegate void OnTransactionDelegate(DataSession sender, TransactionContext transactionContext);
    public delegate void OnDataAccessDelegate(DataSession sender, IDataAccessor dataAccessor);
    public class DataSession : MarshalByRefObject
    {
        private class DataAccessorPool : IDictionary<string, DataAccessor>
        {
            private Dictionary<string, DataAccessor> _items = new Dictionary<string, DataAccessor>(StringComparer.OrdinalIgnoreCase);

            public DataAccessor this[string key]
            {
                get
                {
                    return ((IDictionary<string, DataAccessor>)_items)[key];
                }
                set
                {
                    ((IDictionary<string, DataAccessor>)_items)[key] = value;
                }
            }

            public int Count
            {
                get
                {
                    return ((IDictionary<string, DataAccessor>)_items).Count;
                }
            }

            public bool IsReadOnly
            {
                get
                {
                    return ((IDictionary<string, DataAccessor>)_items).IsReadOnly;
                }
            }

            public ICollection<string> Keys
            {
                get
                {
                    return ((IDictionary<string, DataAccessor>)_items).Keys;
                }
            }

            public ICollection<DataAccessor> Values
            {
                get
                {
                    return ((IDictionary<string, DataAccessor>)_items).Values;
                }
            }

            public void Add(KeyValuePair<string, DataAccessor> item)
            {
                ((IDictionary<string, DataAccessor>)_items).Add(item);
            }

            public void Add(string key, DataAccessor value)
            {
                ((IDictionary<string, DataAccessor>)_items).Add(key, value);
            }

            public void Clear()
            {
                ((IDictionary<string, DataAccessor>)_items).Clear();
            }

            public bool Contains(KeyValuePair<string, DataAccessor> item)
            {
                return ((IDictionary<string, DataAccessor>)_items).Contains(item);
            }

            public bool ContainsKey(string key)
            {
                return ((IDictionary<string, DataAccessor>)_items).ContainsKey(key);
            }

            public void CopyTo(KeyValuePair<string, DataAccessor>[] array, int arrayIndex)
            {
                ((IDictionary<string, DataAccessor>)_items).CopyTo(array, arrayIndex);
            }

            public IEnumerator<KeyValuePair<string, DataAccessor>> GetEnumerator()
            {
                return ((IDictionary<string, DataAccessor>)_items).GetEnumerator();
            }

            public bool Remove(KeyValuePair<string, DataAccessor> item)
            {
                return ((IDictionary<string, DataAccessor>)_items).Remove(item);
            }

            public bool Remove(string key)
            {
                return ((IDictionary<string, DataAccessor>)_items).Remove(key);
            }

            public bool TryGetValue(string key, [MaybeNullWhen(false)] out DataAccessor value)
            {
                return ((IDictionary<string, DataAccessor>)_items).TryGetValue(key, out value);
            }

            IEnumerator IEnumerable.GetEnumerator()
            {
                return ((IDictionary<string, DataAccessor>)_items).GetEnumerator();
            }
        }
        private interface IDataContext
        {
            object? GetData(string name);
            void SetData(string name, object? data);
            void ClearData(string name);
        }
        //private class HttpContextDataContext : IDataContext
        //{
        //    const string _lockerName = "IDataContext.Locker";
        //    HttpContext _context;
        //    public HttpContextDataContext(HttpContext context)
        //    {
        //        _context = context;
        //    }
        //    public object GetData(string name)
        //    {
        //        return _context.Items[name];
        //    }

        //    public void SetData(string name, object data)
        //    {
        //        _context.Items[name] = data;
        //    }

        //    public void ClearData(string name)
        //    {
        //        _context.Items.Remove(name);
        //    }

        //    public void Lock()
        //    {
        //        SemaphoreSlim locker = _context.Items[_lockerName] as SemaphoreSlim;
        //        if (locker == null)
        //        {
        //            lock (_context)
        //            {
        //                locker = _context.Items[_lockerName] as SemaphoreSlim;
        //                if (locker == null)
        //                {
        //                    locker = new SemaphoreSlim(1, 1);
        //                    _context.Items[_lockerName] = locker;
        //                    _context.AddOnRequestCompleted((context) =>
        //                    {
        //                        try
        //                        {
        //                            SemaphoreSlim lk = context.Items[_lockerName] as SemaphoreSlim;
        //                            if (lk != null)
        //                            {
        //                                lk.Dispose();
        //                                _context.Items.Remove(_lockerName);
        //                            }
        //                        }
        //                        catch
        //                        {

        //                        }
        //                    });
        //                }
        //            }
        //        }
        //        locker.Wait();
        //    }

        //    public void Unlock()
        //    {
        //        lock (_context)
        //        {
        //            SemaphoreSlim locker = _context.Items[_lockerName] as SemaphoreSlim;
        //            if (locker != null)
        //            {
        //                locker.Release();
        //            }
        //        }
        //    }
        //}
        private class CallContextDataContext : IDataContext
        {
            private static CallContextDataContext _default = new CallContextDataContext();
            public object? GetData(string name)
            {
                return CallContext.GetData(name);
            }

            public void SetData(string name, object? data)
            {
                CallContext.SetData(name, data);
            }

            public void ClearData(string name)
            {
                CallContext.FreeNamedDataSlot(name);
            }

            public static CallContextDataContext Default
            {
                get
                {
                    return _default;
                }
            }
        }
        private class DataSourceContext : IDisposable
        {
            public DataSourceContext(DataSession session)
            {
            }

            private bool _disposed;
            private void dispose(bool disposing)
            {
                if (!_disposed)
                {
                    _disposed = true;
                    DataSession.RestoreSession();
                    if (disposing)
                        GC.SuppressFinalize(this);
                }
            }
            public void Dispose()
            {
                dispose(true);
            }
            ~DataSourceContext()
            {
                dispose(false);
            }
        }

        public DataSession()
            : this(null)
        {

        }
        public DataSession(IEnumerable<IConnectionStringSettings>? connectionStrings) : this(connectionStrings, null)
        {
        }
        public DataSession(IEnumerable<IConnectionStringSettings>? connectionStrings, IDataSessionContext? dataSessionContext)
        {
            DataSessionContext = dataSessionContext ?? LazyDataSessionContext.Default;
            _connectionStringList = new ConnectionStringList(connectionStrings);
            _prevSession = _getCurrent();
        }

        private static readonly string _sessionStorgeName = "DataSessionCallContextCacheKey";
        private DataSession? _prevSession;

        private Dictionary<IDbTransaction, TransactionContext> _transactionContextMap = new Dictionary<IDbTransaction, TransactionContext>();
        public TransactionContext DefaultTrnasactionContext { get; } = new TransactionContext(null, null);
        public bool InTransaction
        {
            get
            {
                return _transactionContextMap.Any();
            }
        }

        private static DataSession? _getCurrent()
        {
            return CallContextDataContext.Default.GetData(_sessionStorgeName) as DataSession;
        }
        private static void _setCurrent(DataSession session)
        {
            CallContextDataContext.Default.SetData(_sessionStorgeName, session);
        }
        private static void _clearCurrent()
        {
            CallContextDataContext.Default.ClearData(_sessionStorgeName);
        }
        public static DataSession Current
        {
            get
            {
                DataSession? session = _getCurrent();
                if (session == null)
                {
                    session = _createSession($"{ProcessContext.Current.Request.Url}");
                    _setCurrent(session);
                }
                return session;
            }
        }

        private DataAccessorPool _dataAccessorPool = new DataAccessorPool();
        private ConnectionStringList _connectionStringList;
        public static bool EnabledConnectionsReadonlyAssembling
        {
            get
            {
                return Configurations.Instance.GetAppSettingValue("EnabledConnectionsReadonlyAssembling", false).ToBoolean(true);
            }
        }
        private ConnectionStringList _defaultConnectionStringList
        {
            get
            {
                return new ConnectionStringList(Configurations.Instance.ConnectionStrings);
            }
        }
        private static IEnumerable<IConnectionStringSettings> _convertToEnumerable(IConnectionStringSettingsCollection? connectionStringSettings)
        {
            if (connectionStringSettings != null)
            {
                foreach (IConnectionStringSettings item in connectionStringSettings)
                    yield return item;
            }
        }
        private const string _applicationIntentName = "ApplicationIntent";
        private const string _readonlyApplicationIntentValue = "ReadOnly";
        private const string _multiSubnetFailoverName = "MultiSubnetFailover";
        private const string _trueMultiSubnetFailoverValue = "True";
        private static IEnumerable<IConnectionStringSettings> _assemblConnectionStrings(IConnectionStringSettingsCollection? connectionStringSettings)
        {
            return _assemblConnectionStrings(_convertToEnumerable(connectionStringSettings));
        }
        private static IEnumerable<IConnectionStringSettings> _assemblConnectionStrings(IEnumerable<IConnectionStringSettings> connectionStringSettings)
        {
            if (connectionStringSettings != null)
            {
                Dictionary<string, string> settings = new Dictionary<string, string>(32);
                foreach (IConnectionStringSettings item in connectionStringSettings)
                {
                    if (!string.IsNullOrWhiteSpace(item.ConnectionString))
                    {
                        settings.Clear();
                        foreach (var s in item.ConnectionString.Split(';'))
                        {
                            if (!string.IsNullOrWhiteSpace(s))
                            {
                                var ss = s.Split('=');
                                settings[ss[0]] = ss.Length > 1 ? ss[1] : string.Empty;
                            }
                        }
                        settings[_applicationIntentName] = _readonlyApplicationIntentValue;
                        settings[_multiSubnetFailoverName] = _trueMultiSubnetFailoverValue;
                        yield return Configurations.Instance.CreateConnectionStrings($"{item.Name}.{_readonlyApplicationIntentValue}", string.Join(";", settings.Select(t => $"{t.Key}={t.Value}")), item.ProviderName);
                    }
                }
            }
        }
        private static ConnectionStringList _defaultReadonlyAssemblingConnectionStringList
        {
            get
            {
                return new ConnectionStringList(_assemblConnectionStrings(Configurations.Instance.ConnectionStrings));
            }
        }
        private DataAccessor? _getDataAccessor(string name)
        {
            DataAccessorPool pool = _dataAccessorPool;
            if (pool != null)
            {
                DataAccessor? ret;
                if (pool.TryGetValue(name, out ret))
                    return ret;
            }
            return null;
        }
        private void _removeDataAccessor(string name)
        {
            _dataAccessorPool.Remove(name);
        }
        private void _setDataAccessor(DataAccessor dataAccessor, string name)
        {
            if (dataAccessor == null)
                _dataAccessorPool.Remove(name);
            else
                _dataAccessorPool[name] = dataAccessor;
        }
        private static IConnectionStringSettings? _findDataSource(ConnectionStringList datasourceList, string name)
        {
            if (datasourceList != null)
            {
                if (string.IsNullOrWhiteSpace(name))
                {
                    if (datasourceList.Count > 0)
                        return datasourceList[0];
                }
                else
                {
                    IConnectionStringSettings? settings = datasourceList[name];
                    if (settings == null)
                    {
                        int idx = name.LastIndexOf('.');
                        if (idx > 0)
                            return _findDataSource(datasourceList, name[..idx]);
                        else
                            return default;
                    }
                    return settings;
                }
            }
            return null;
        }
        private IConnectionStringSettings _loadDataSource(string name)
        {
            IConnectionStringSettings? datasource;
            datasource = _findDataSource(_connectionStringList, name);
            if (datasource == null)
            {
                datasource = _findDataSource(_defaultConnectionStringList, name);
            }
            if (EnabledConnectionsReadonlyAssembling)
            {
                if (datasource == null)
                {
                    datasource = _findDataSource(new ConnectionStringList(_assemblConnectionStrings(_connectionStringList)), name);
                }
                if (datasource == null)
                {
                    datasource = _findDataSource(new ConnectionStringList(_defaultReadonlyAssemblingConnectionStringList), name);
                }
            }
            //当前数据上下文找不到就找继承的数据上下文中是否有数据源
            if (datasource == null && _prevSession != null)
                datasource = _prevSession._loadDataSource(name);
            if (datasource == null)
                throw new ArgumentException(string.Format("指定名称为\"{0}\"的数据源不存在", name), "name");
            return datasource;
        }

        public IDataSessionContext DataSessionContext
        {
            get;
            set;
        }
        public ConnectionStringList GetDataSource()
        {
            return _connectionStringList;
        }
        public void SetDataSource(ConnectionStringList sources)
        {
            _connectionStringList = sources;
        }
        public void SetDataSource(IConnectionStringSettings source)
        {
            _connectionStringList.Set(source);
        }
        public void AddDataSource(IConnectionStringSettings source)
        {
            _connectionStringList.Add(source);
        }
        public void RemoveDataSource(IConnectionStringSettings source)
        {
            _connectionStringList.Remove(source);
        }
        public void RemoveDataSource(string source)
        {
            _connectionStringList.Remove(source);
        }
        public void ClearDataSource()
        {
            _connectionStringList.Clear();
        }
        public IDataAccessor OpenDataAccessor(string name = "", string userId = "")
        {
            DataAccessor? dataAccessor = _getDataAccessor(name);
            if (dataAccessor == null)
            {
                IConnectionStringSettings ds = _loadDataSource(name);
                dataAccessor = new DataAccessor(this, ds.ProviderName, ds.ConnectionString, userId: userId);
                _setDataAccessor(dataAccessor, name);
            }
            return SimplyDataAccessor.Create(dataAccessor);
        }
        public async ValueTask<IDataAccessor> OpenDataAccessorAsync(string name = "", string userId = "", CancellationToken cancellationToken = default)
        {
            DataAccessor? dataAccessor = _getDataAccessor(name);
            if (dataAccessor == null)
            {
                IConnectionStringSettings ds = _loadDataSource(name);
                dataAccessor = new DataAccessor(this, ds.ProviderName, ds.ConnectionString, userId: userId);
                _setDataAccessor(dataAccessor, name);
            }
            return await SimplyDataAccessor.CreateAsync(dataAccessor, cancellationToken);
        }

        public IDataAccessor OpenDataAccessor(string connName, string providerName, string connectionString, string userId = "")
        {
            DataAccessor? dataAccessor = _getDataAccessor(connName);
            if (dataAccessor == null)
            {
                dataAccessor = new DataAccessor(this, providerName, connectionString, userId: userId);
                _setDataAccessor(dataAccessor, connName);
            }
            return SimplyDataAccessor.Create(dataAccessor);
        }
        public async ValueTask<IDataAccessor> OpenDataAccessorAsync(string connName, string providerName, string connectionString, string userId = "", CancellationToken cancellationToken = default)
        {
            DataAccessor? dataAccessor = _getDataAccessor(connName);
            if (dataAccessor == null)
            {
                dataAccessor = new DataAccessor(this, providerName, connectionString, userId: userId);
                _setDataAccessor(dataAccessor, connName);
            }
            return await SimplyDataAccessor.CreateAsync(dataAccessor, cancellationToken);
        }


        public IDataAccessor CreateNewDataAccessor(string name, string userId = "")
        {
            IConnectionStringSettings ds = _loadDataSource(name);
            return SimplyDataAccessor.Create(new DataAccessor(this, ds.ProviderName, ds.ConnectionString, userId: userId));
        }
        public async ValueTask<IDataAccessor> CreateNewDataAccessorAsync(string name, string userId = "", CancellationToken cancellationToken = default)
        {
            IConnectionStringSettings ds = _loadDataSource(name);
            return await SimplyDataAccessor.CreateAsync(new DataAccessor(this, ds.ProviderName, ds.ConnectionString, userId: userId), cancellationToken);
        }
        public IDisposable BeginDataSourceContext(params IConnectionStringSettings[] sources)
        {
            return new DataSourceContext(NewSession(sources));
        }

        internal void NotifyOpenConnection(IDbConnection connection, IDbDataAccessor dataAccessor)
        {
            OnOpenConnection?.Invoke(this, connection);
        }
        internal TransactionContext? NotifyBeginTransaction(IDbTransaction transaction, IDbDataAccessor dataAccessor)
        {
            if (!_transactionContextMap.TryGetValue(transaction, out TransactionContext? transactionContext) && transactionContext != null)
            {
                transactionContext = new TransactionContext(transaction, dataAccessor);
                _transactionContextMap[transaction] = transactionContext;
                OnBeginTransaction?.Invoke(this, transactionContext);
            }
            return transactionContext;
        }

        internal void NotifyCloseConnection(IDbConnection connection, IDbDataAccessor dataAccessor)
        {
            OnCloseConnection?.Invoke(this, connection);
        }
        internal void NotifyEndTransaction(IDbTransaction transaction, bool rollbacked, Exception? exception, IDbDataAccessor dataAccessor)
        {
            if (_transactionContextMap.TryGetValue(transaction, out TransactionContext? transactionContext) && transactionContext != null)
            {
                _transactionContextMap.Remove(transaction);
                transactionContext.Exception = exception;
                transactionContext.Rollbacked = rollbacked;
                OnEndTransaction?.Invoke(this, transactionContext);
            }
        }

        internal void NotifyCommitTransaction(IDbTransaction transaction)
        {
            if (_transactionContextMap.TryGetValue(transaction, out TransactionContext? transactionContext) && transactionContext != null)
            {
                OnCommitTransaction?.Invoke(this, transactionContext);
                DefaultTrnasactionContext.Merge(transactionContext);
                _transactionContextMap.Remove(transaction);
            }
        }

        public void RecordUpdate(IDbTransaction? transaction, string tableName, IEnumerable<KeyValuePair<string, object?>> value, bool keepNullValue = false)
        {
            if (transaction == null)
            {
                DefaultTrnasactionContext.RecordUpdate(tableName, value, keepNullValue);
            }
            else if (_transactionContextMap.TryGetValue(transaction, out TransactionContext? context) && context != null)
            {
                context.RecordUpdate(tableName, value, keepNullValue);
            }
        }
        public void RecordInsert(IDbTransaction? transaction, string tableName, IEnumerable<KeyValuePair<string, object?>> value, bool keepNullValue = false)
        {
            if (transaction == null)
            {
                DefaultTrnasactionContext.RecordInsert(tableName, value, keepNullValue);
            }
            else if (_transactionContextMap.TryGetValue(transaction, out TransactionContext? context) && context != null)
            {
                context.RecordInsert(tableName, value, keepNullValue);
            }
        }
        public void RecordRemove(IDbTransaction? transaction, string tableName, IEnumerable<KeyValuePair<string, object?>> value, bool keepNullValue = false)
        {
            if (transaction == null)
            {
                DefaultTrnasactionContext.RecordRemove(tableName, value, keepNullValue);
            }
            else if (_transactionContextMap.TryGetValue(transaction, out TransactionContext? context) && context != null)
            {
                context.RecordRemove(tableName, value, keepNullValue);
            }
        }

        private static DataObject[] _emptyDataObjectList = new DataObject[] { };
        public IEnumerable<DataObject> GetUpdates(IDbTransaction? transaction)
        {
            if (transaction == null)
            {
                return DefaultTrnasactionContext.Updates;
            }
            else if (_transactionContextMap.TryGetValue(transaction, out TransactionContext? context) && context != null)
            {
                return context.Updates;
            }
            return _emptyDataObjectList;
        }
        public IEnumerable<DataObject> GetInserts(IDbTransaction? transaction)
        {
            if (transaction == null)
            {
                return DefaultTrnasactionContext.Inserts;
            }
            else if (_transactionContextMap.TryGetValue(transaction, out TransactionContext? context) && context != null)
            {
                return context.Inserts;
            }
            return _emptyDataObjectList;
        }
        public IEnumerable<DataObject> GetRemoves(IDbTransaction? transaction)
        {
            if (transaction == null)
            {
                return DefaultTrnasactionContext.Removes;
            }
            else if (_transactionContextMap.TryGetValue(transaction, out TransactionContext? context) && context != null)
            {
                return context.Removes;
            }
            return _emptyDataObjectList;
        }
        public IEnumerable<DataObject> Updates
        {
            get
            {
                return DefaultTrnasactionContext.Updates;
            }
        }
        public IEnumerable<DataObject> Inserts
        {
            get
            {
                return DefaultTrnasactionContext.Inserts;
            }
        }
        public IEnumerable<DataObject> Removes
        {
            get
            {
                return DefaultTrnasactionContext.Removes;
            }
        }

        public void ClearUpdates(IDbTransaction? transaction)
        {
            if (transaction == null)
            {
                DefaultTrnasactionContext.ClearUpdates();
            }
            else if (_transactionContextMap.TryGetValue(transaction, out TransactionContext? context))
            {
                context?.ClearUpdates();
            }
        }

        public void ClearInserts(IDbTransaction? transaction)
        {
            if (transaction == null)
            {
                DefaultTrnasactionContext.ClearInserts();
            }
            else if (_transactionContextMap.TryGetValue(transaction, out TransactionContext? context))
            {
                context?.ClearInserts();
            }
        }

        public void ClearRemoves(IDbTransaction? transaction)
        {
            TransactionContext? context;
            if (transaction == null)
            {
                DefaultTrnasactionContext.ClearRemoves();
            }
            else if (_transactionContextMap.TryGetValue(transaction, out context))
            {
                context?.ClearRemoves();
            }
        }

        public void ClearAllChanges(IDbTransaction? transaction)
        {
            TransactionContext? context;
            if (transaction == null)
            {
                DefaultTrnasactionContext.ClearAllChanges();
            }
            else if (_transactionContextMap.TryGetValue(transaction, out context))
            {
                context?.ClearAllChanges();
            }
        }

        public void SetDataSessionContext(Func<string>? getUserId, Func<DateTimeOffset>? getNow = null, Func<Guid>? getGuid = null)
        {
            DataSessionContext = new LazyDataSessionContext(getUserId, getNow, getGuid);
        }

        public static event OnNewDataSessionDelegate? OnNewDataSession;
        public static event OnRestoreSessionDelegate? OnRestoreSession;
        public event OnConnectionDelegate? OnOpenConnection;
        public event OnConnectionDelegate? OnCloseConnection;
        public event OnTransactionDelegate? OnBeginTransaction;
        public event OnTransactionDelegate? OnEndTransaction;
        public event OnTransactionDelegate? OnCommitTransaction;
        private static DataSession _createSession(string sessionName)
        {
            if (OnNewDataSession != null)
            {
                List<IConnectionStringSettings> sourcesList = new List<IConnectionStringSettings>();
                OnNewDataSession(sessionName, sourcesList);
                return new DataSession(sourcesList);
            }
            return new DataSession();
        }
        private static DataSession _createSession(string sessionName, IEnumerable<IConnectionStringSettings> sources)
        {
            if (OnNewDataSession != null)
            {
                List<IConnectionStringSettings> sourcesList = new List<IConnectionStringSettings>(sources);
                OnNewDataSession(sessionName, sourcesList);
                sources = sourcesList;
            }
            return new DataSession(sources);
        }
        public static DataSession NewSession(IEnumerable<IConnectionStringSettings> sources)
        {
            return NewSession("", sources);
        }
        public static DataSession NewSession(string sessionName, IEnumerable<IConnectionStringSettings> sources)
        {
            DataSession session = _createSession(sessionName, sources);
            if (session._prevSession != null)
                session.DataSessionContext = session._prevSession.DataSessionContext;
            _setCurrent(session);
            return session;
        }
        public static DataSession NewSession(string sessionName, params IConnectionStringSettings[] sources)
        {
            return NewSession(sessionName, (IEnumerable<IConnectionStringSettings>)sources);
        }
        public static DataSession NewSession(params IConnectionStringSettings[] sources)
        {
            return NewSession("", (IEnumerable<IConnectionStringSettings>)sources);
        }
        public static void RestoreSession()
        {
            DataSession? current = _getCurrent();
            if (current != null)
            {
                OnRestoreSession?.Invoke(current, current._prevSession);
                if (current._prevSession != null)
                {
                    _setCurrent(current._prevSession);
                    current._prevSession.DefaultTrnasactionContext.Merge(current.DefaultTrnasactionContext);
                }
                else
                {
                    _clearCurrent();
                }
            }
        }
    }
}
