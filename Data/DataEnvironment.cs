using EosCore.Common.App;
using EosCore.Common.Settings;
using System;
using System.Collections.Generic;
using System.Data;
using System.Data.Common;
using System.Diagnostics.CodeAnalysis;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EosCore.Common.Data
{
    public class DataEnvironment
    {
        public const string DefaultDbProviderName = "System.Data.SqlClient";
        private object _listObject = new object();
        private System.Collections.Concurrent.ConcurrentBag<IDataEnvironment> _list = new System.Collections.Concurrent.ConcurrentBag<IDataEnvironment>();
        private bool _doTryGetDbProviderFactory(string? providerName, [NotNullWhen(true)] out IDbProviderFactory? dbProviderFactory)
        {
            if (string.IsNullOrEmpty(providerName))
            {
                providerName = DefaultDbProviderName;
            }
            foreach (var item in _list)
            {
                if (item.TryGetDbProviderFactory(providerName, out dbProviderFactory))
                    return true;
            }
            if (DbProviderFactories.TryGetFactory(providerName, out DbProviderFactory? factory))
            {
                dbProviderFactory = new DbClientFactory(providerName, factory, null, null);
                return true;
            }
            dbProviderFactory = default;
            return false;
        }
        public static bool TryGetDbProviderFactory(string? providerName, [NotNullWhen(true)] out IDbProviderFactory? dbProviderFactory)
        {
            return Instance._doTryGetDbProviderFactory(providerName, out dbProviderFactory);
        }
        private bool _doTryGetDbProviderFactory(IDbConnection connection, [NotNullWhen(true)] out IDbProviderFactory? dbProviderFactory)
        {
            foreach (var item in _list)
            {
                if (item.TryGetDbProviderFactory(connection, out dbProviderFactory))
                    return true;
            }
            dbProviderFactory = default;
            return false;
        }
        private bool _doTryGetStoreConnection<T>(T connection, [NotNullWhen(true)] out T? storeConnection)
            where T : IDbConnection
        {
            foreach (var item in _list)
            {
                if (item.TryGetStoreConnection(connection, out storeConnection))
                    return true;
            }
            storeConnection = default;
            return false;
        }
        private bool _doTryGetStoreTransaction<T>(T transaction, [NotNullWhen(true)] out T? storeTransaction) 
            where T : IDbTransaction
        {
            foreach (var item in _list)
            {
                if (item.TryGetStoreTransaction(transaction, out storeTransaction))
                    return true;
            }
            storeTransaction = default;
            return false;
        }
        public static bool TryGetDbProviderFactory(IDbConnection connection, [NotNullWhen(true)] out IDbProviderFactory? dbProviderFactory)
        {
            return Instance._doTryGetDbProviderFactory(connection, out dbProviderFactory);
        }
        public static bool TryGetStoreConnection<T>(T connection, [NotNullWhen(true)] out T? storeConnection)
            where T : IDbConnection
        {
            return Instance._doTryGetStoreConnection(connection, out storeConnection);
        }
        public static bool TryGetStoreTransaction<T>(T transaction, [NotNullWhen(true)] out T? storeTransaction)
            where T : IDbTransaction
        {
            return Instance._doTryGetStoreTransaction(transaction, out storeTransaction);
        }
        public void Registe(IDataEnvironment dataEnvironment)
        {
            if (dataEnvironment == null)
                throw new ArgumentNullException(nameof(dataEnvironment));
            lock (_listObject)
            {
                if (!_list.Any(environment => environment == dataEnvironment))
                    _list.Add(dataEnvironment);
            }
        }
        public static DataEnvironment Instance
        {
            get;
        } = new DataEnvironment();
        private DataEnvironment()
        {

        }
    }
    public interface IDataEnvironment
    {
        bool TryGetDbProviderFactory(string providerName, [NotNullWhen(true)] out IDbProviderFactory? dbProviderFactory);
        bool TryGetDbProviderFactory(IDbConnection connection, [NotNullWhen(true)] out IDbProviderFactory? dbProviderFactory);
        bool TryGetStoreConnection<T>(T connection, [NotNullWhen(true)] out T? storeConnection) where T : IDbConnection;
        bool TryGetStoreTransaction<T>(T transaction, [NotNullWhen(true)] out T? storeTransaction) where T : IDbTransaction;
    }
}
