using System;
using System.Collections.Generic;
using System.Data;
using System.Data.Common;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EosCore.Common.Data
{
    public class DbClientFactory : IDbProviderFactory
    {
        private DbProviderFactory _factory;
        private Func<IDbConnection, string> _getConnDataSource;
        private Func<IDbConnection, string> _getConnServerVersion;
        private static string _defaultGetConnDataSource(IDbConnection conn)
        {
            if (conn is DbConnection dbConn)
                return dbConn.DataSource;
            return string.Empty;
        }
        private static string _defaultGetConnServerVersion(IDbConnection conn)
        {
            if (conn is DbConnection dbConn)
                return dbConn.ServerVersion;
            return string.Empty;
        }
        public DbClientFactory(string providerName, DbProviderFactory factory, Func<IDbConnection, string>? getConnDataSource, Func<IDbConnection, string>? getConnServerVersion)
        {
            _factory = factory;
            _getConnDataSource = getConnDataSource ?? _defaultGetConnDataSource;
            _getConnServerVersion = getConnServerVersion ?? _defaultGetConnServerVersion;
            ProviderName = providerName;
        }

        public string ProviderName { get; private set; }

        public IDbCommand? CreateCommand()
        {
            return _factory.CreateCommand();
        }

        public IDbConnection? CreateConnection()
        {
            return _factory.CreateConnection();
        }

        public IDbDataAdapter? CreateDataAdapter()
        {
            return _factory.CreateDataAdapter();
        }

        public IDbDataParameter? CreateParameter()
        {
            return _factory.CreateParameter();
        }
        public string GetDataSource(IDbConnection conn)
        {
            return _getConnDataSource(conn);
        }
        public string GetServerVersion(IDbConnection conn)
        {
            return _getConnServerVersion(conn);
        }
    }
}
