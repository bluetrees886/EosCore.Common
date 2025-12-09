using System;
using System.Collections.Generic;
using System.Data;
using System.Data.Common;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EosCore.Common.Data
{
    public interface IDbProviderFactory
    {
        //
        // 摘要:
        //     返回实现 System.Data.Common.DbCommand 类的提供程序类的一个新实例。
        //
        // 返回结果:
        //     System.Data.Common.DbCommand 的新实例。
        IDbCommand? CreateCommand();
        //
        // 摘要:
        //     返回实现 System.Data.Common.DbConnection 类的提供程序类的一个新实例。
        //
        // 返回结果:
        //     System.Data.Common.DbConnection 的新实例。
        IDbConnection? CreateConnection();
        //
        // 摘要:
        //     返回实现 System.Data.Common.DbDataAdapter 类的提供程序类的一个新实例。
        //
        // 返回结果:
        //     System.Data.Common.DbDataAdapter 的新实例。
        IDbDataAdapter? CreateDataAdapter();
        //
        // 摘要:
        //     返回实现 System.Data.Common.DbParameter 类的提供程序类的一个新实例。
        //
        // 返回结果:
        //     System.Data.Common.DbParameter 的新实例。
        IDbDataParameter? CreateParameter();
        //
        // 摘要:
        //     返回Conn的DataSource。
        //
        // 返回结果:
        //     String类型的DataSource。
        string GetDataSource(IDbConnection conn);
        string GetServerVersion(IDbConnection conn);
        string ProviderName { get; }
    }
}
