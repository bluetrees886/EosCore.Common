using System;
using System.Collections.Generic;
using System.Data;
using System.Data.Common;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading.Tasks;

namespace EosCore.Common.Data
{
    public static class IDbConnectionExtensions
    {
        //private static Regex _dataSourceReg = new Regex(@"^(.+;)?Data Source=([^;]*);?", RegexOptions.Compiled | RegexOptions.IgnoreCase);
        //private static string _getDataSource(string value)
        //{
        //    if (!string.IsNullOrEmpty(value))
        //    {
        //        var match = _dataSourceReg.Match(value);
        //        if (match != null && match.Success && match.Groups.Count > 2)
        //            return match.Groups[2].Value;
        //    }
        //    return string.Empty;
        //}
        //public static string GetDataSource(this IDbConnection conn)
        //{
        //    if (conn is AdomdConnection adomdConn)
        //        return _getDataSource(adomdConn.ConnectionString);
        //    DbConnection dbconn = conn as DbConnection;
        //    return dbconn?.DataSource;
        //}
    }
}
