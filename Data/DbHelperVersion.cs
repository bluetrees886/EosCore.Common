using System;
using System.Collections.Generic;
using System.Data;
using System.Data.Common;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EosCore.Common.Data
{
    public static partial class DbHelper
    {
        public const string SqlServer60RTMVersion = "6.00.121";
        public const string SqlServer60SP1Version = "6.00.124";
        public const string SqlServer60SP2Version = "6.00.139";
        public const string SqlServer60SP3Version = "6.00.151";
        public const string SqlServer65RTMVersion = "6.50.201";
        public const string SqlServer65SP1Version = "6.50.213";
        public const string SqlServer65SP2Version = "6.50.240";
        public const string SqlServer65SP3Version = "6.50.258";
        public const string SqlServer65SP4Version = "6.50.281";
        public const string SqlServer65SP5Version = "6.50.416";
        public const string SqlServer70Beat3Version = "7.00.517";
        public const string SqlServer70RTMVersion = "7.0.623";
        public const string SqlServer70SP1Version = "7.0.699";
        public const string SqlServer70SP2Version = "7.0.842";
        public const string SqlServer70SP3Version = "7.0.961";
        public const string SqlServer70SP4Version = "7.0.1063";
        public const string SqlServer2000EAP4Version = "8.00.047";
        public const string SqlServer2000RTMVersion = "8.0.194";
        public const string SqlServer2000SP1Version = "8.0.384";
        public const string SqlServer2000SP2Version = "8.0.532";
        public const string SqlServer2000SP3Version = "8.0.760";
        public const string SqlServer2000SP4Version = "8.0.2039";
        public const string SqlServer2005RTMVersion = "9.0.1399.06";
        public const string SqlServer2005SP1Version = "9.0.2047";
        public const string SqlServer2005SP2Version = "9.0.3042";
        public const string SqlServer2005SP3Version = "9.0.4035";
        public const string SqlServer2005SP4Version = "9.0.5000";
        public const string SqlServer2008CTP1Version = "10.00.1019";
        public const string SqlServer2008RTMVersion = "10.0.1600.22";
        public const string SqlServer2008SP1Version = "10.0.2531.0";
        public const string SqlServer2008SP2Version = "10.0.4000.0";
        public const string SqlServer2008SP3Version = "10.0.5500.0";
        public const string SqlServer2008SP4Version = "10.0.6000.29";
        public const string SqlServer2008R2CTP1Version = "10.50.1092";
        public const string SqlServer2008R2RTMVersion = "10.50.1600.1";
        public const string SqlServer2008R2SP1Version = "10.50.2500.0";
        public const string SqlServer2008R2SP2Version = "10.50.4000.0";
        public const string SqlServer2008R2SP3Version = "10.50.6000.34";
        public const string SqlServer2012CTP1Version = "11.00.1103";
        public const string SqlServer2012RTMVersion = "11.0.2100.60";
        public const string SqlServer2012SP1Version = "11.0.3000.0";
        public const string SqlServer2012SP2Version = "11.0.5058.0";
        public const string SqlServer2012SP3Version = "11.0.6020.0";
        public const string SqlServer2012SP4Version = "11.0.7001.0";
        public const string SqlServer2014CTP1Version = "11.00.9120";
        public const string SqlServer2014RTMVersion = "12.0.2000.8";
        public const string SqlServer2014SP1Version = "12.0.4100.1";
        public const string SqlServer2014SP2Version = "12.0.5000.0";
        public const string SqlServer2014SP3Version = "12.0.6024.0";
        public const string SqlServer2016RTMVersion = "13.0.1601.5";
        public const string SqlServer2016SP2SP1Version = "13.0.5026.0";
        public const string SqlServer2016Version = "11.00.9120";
        public const string SqlServer2017RTMVersion = "14.0.1000.169";
        public const string SqlServer2017CU17Version = "14.0.3238.1";
        public const string SqlServer2017CU18Version = "14.0.3257.3";
        public const string SqlServer2017CU20Version = "14.0.3294.2";
        public const string SqlServer20191RTMVersion = "15.0.2000.5";
        public const string SqlServer20191CU4Version = "15.0.4033.1";
        public const string DefaultProviderName = "System.Data.SqlClient";
        private static bool _tryGetDbVersion(IDbConnection conn, out string version)
        {
            if (DataEnvironment.TryGetDbProviderFactory(conn, out IDbProviderFactory? dbProviderFactory) && dbProviderFactory != null)
            {
                version = dbProviderFactory.GetServerVersion(conn);
                return true;
            }
            if (conn is DbConnection dbconn)
            {
                version = dbconn.ServerVersion;
                return true;
            }
            version = string.Empty;
            return false;
        }

        public static string? GetVersion(IDbConnection conn)
        {
            string version;
            if (_tryGetDbVersion(conn, out version))
                return version;
            return default;
        }
    }
}
