using EosCore.Common.Data.Schema;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading;
using System.Threading.Tasks;

namespace EosCore.Common.Data
{
    public static class DbSchemaHelper
    {
        public static async ValueTask<IEnumerable<IDbTable>> ListTablesAsync(IDbConnection conn, IDbTransaction? trans, CancellationToken cancellationToken)
        {
            using (var reader = await DbHelper.SelectReaderAsync(cancellationToken, "SELECT * FROM INFORMATION_SCHEMA.TABLES;", conn, trans))
            {
                return await DbHelper.DataReaderToAsync<DbTable>(cancellationToken, reader, DbTable.SetProperties, DbTable.GetNameFromInformationSchema);
            }
        }
        public static async ValueTask<IEnumerable<IDbKeyColumn>> ListTableKeyColumnsAsync(string schema, string owner, IDbConnection conn, IDbTransaction? trans, CancellationToken cancellationToken)
        {
            using (var reader = await DbHelper.SelectReaderAsync(cancellationToken, "SELECT Constraints.CONSTRAINT_TYPE, KeyColumn.* FROM INFORMATION_SCHEMA.KEY_COLUMN_USAGE KeyColumn LEFT JOIN INFORMATION_SCHEMA.TABLE_CONSTRAINTS Constraints ON KeyColumn.CONSTRAINT_SCHEMA = Constraints.CONSTRAINT_SCHEMA AND KeyColumn.CONSTRAINT_NAME = Constraints.CONSTRAINT_NAME AND KeyColumn.TABLE_SCHEMA = Constraints.TABLE_SCHEMA AND KeyColumn.TABLE_NAME = Constraints.TABLE_NAME AND KeyColumn.TABLE_CATALOG = Constraints.TABLE_CATALOG AND KeyColumn.CONSTRAINT_CATALOG = Constraints.CONSTRAINT_CATALOG WHERE KeyColumn.TABLE_SCHEMA = {0} AND KeyColumn.TABLE_NAME = {1};", conn, trans, CommandType.Text, true, -1, schema, owner))
            {
                return await DbHelper.DataReaderToAsync<DbKeyColumn>(cancellationToken, reader, DbKeyColumn.SetProperties, DbKeyColumn.GetNameFromInformationSchema);
            }
        }
        public static async ValueTask<IEnumerable<IDbKeyColumn>> ListTableKeyColumnsAsync(string owner, IDbConnection conn, IDbTransaction? trans, CancellationToken cancellationToken)
        {
            using (var reader = await DbHelper.SelectReaderAsync(cancellationToken, "SELECT Constraints.CONSTRAINT_TYPE, KeyColumn.* FROM INFORMATION_SCHEMA.KEY_COLUMN_USAGE KeyColumn LEFT JOIN INFORMATION_SCHEMA.TABLE_CONSTRAINTS Constraints ON KeyColumn.CONSTRAINT_SCHEMA = Constraints.CONSTRAINT_SCHEMA AND KeyColumn.CONSTRAINT_NAME = Constraints.CONSTRAINT_NAME AND KeyColumn.TABLE_SCHEMA = Constraints.TABLE_SCHEMA AND KeyColumn.TABLE_NAME = Constraints.TABLE_NAME AND KeyColumn.TABLE_CATALOG = Constraints.TABLE_CATALOG AND KeyColumn.CONSTRAINT_CATALOG = Constraints.CONSTRAINT_CATALOG WHERE KeyColumn.TABLE_NAME = {0};", conn, trans, CommandType.Text, true, -1, owner))
            {
                return await DbHelper.DataReaderToAsync<DbKeyColumn>(cancellationToken, reader, DbKeyColumn.SetProperties, DbKeyColumn.GetNameFromInformationSchema);
            }
        }
        public static async ValueTask<IEnumerable<IDbKeyColumn>> ListTableKeyColumnsAsync(IDbConnection conn, IDbTransaction? trans, CancellationToken cancellationToken)
        {
            using (var reader = await DbHelper.SelectReaderAsync(cancellationToken, "SELECT Constraints.CONSTRAINT_TYPE, KeyColumn.* FROM INFORMATION_SCHEMA.KEY_COLUMN_USAGE KeyColumn LEFT JOIN INFORMATION_SCHEMA.TABLE_CONSTRAINTS Constraints ON KeyColumn.CONSTRAINT_SCHEMA = Constraints.CONSTRAINT_SCHEMA AND KeyColumn.CONSTRAINT_NAME = Constraints.CONSTRAINT_NAME AND KeyColumn.TABLE_SCHEMA = Constraints.TABLE_SCHEMA AND KeyColumn.TABLE_NAME = Constraints.TABLE_NAME AND KeyColumn.TABLE_CATALOG = Constraints.TABLE_CATALOG AND KeyColumn.CONSTRAINT_CATALOG = Constraints.CONSTRAINT_CATALOG;", conn, trans, CommandType.Text, true, -1))
            {
                return await DbHelper.DataReaderToAsync<DbKeyColumn>(cancellationToken, reader, DbKeyColumn.SetProperties, DbKeyColumn.GetNameFromInformationSchema);
            }
        }
        public static async ValueTask<IEnumerable<IDbColumn>> ListTableColumnsAsync(string schema, string owner, IDbConnection conn, IDbTransaction? trans, CancellationToken cancellationToken)
        {
            using (var reader = await DbHelper.SelectReaderAsync(cancellationToken, "SELECT * FROM INFORMATION_SCHEMA.COLUMNS WHERE TABLE_SCHEMA = {0} AND TABLE_NAME = {1};", conn, trans, CommandType.Text, true, -1, schema, owner))
            {
                return await DbHelper.DataReaderToAsync<DbColumn>(cancellationToken, reader, DbColumn.SetProperties, DbColumn.GetNameFromInformationSchema);
            }
        }
        public static async ValueTask<IEnumerable<IDbColumn>> ListTableColumnsAsync(string owner, IDbConnection conn, IDbTransaction? trans, CancellationToken cancellationToken)
        {
            using (var reader = await DbHelper.SelectReaderAsync(cancellationToken, "SELECT * FROM INFORMATION_SCHEMA.COLUMNS WHERE TABLE_NAME = {0};", conn, trans, CommandType.Text, true, -1, owner))
            {
                return await DbHelper.DataReaderToAsync<DbColumn>(cancellationToken, reader, DbColumn.SetProperties, DbColumn.GetNameFromInformationSchema);
            }
        }
        public static async ValueTask<IEnumerable<IDbColumn>> ListTableColumnsAsync(IDbConnection conn, IDbTransaction? trans, CancellationToken cancellationToken)
        {
            using (var reader = await DbHelper.SelectReaderAsync(cancellationToken, "SELECT * FROM INFORMATION_SCHEMA.COLUMNS;", conn, trans))
            {
                return await DbHelper.DataReaderToAsync<DbColumn>(cancellationToken, reader, DbColumn.SetProperties, DbColumn.GetNameFromInformationSchema);
            }
        }
        public static async ValueTask<IEnumerable<IDbRoutine>> ListRoutinesAsync(IDbConnection conn, IDbTransaction? trans, CancellationToken cancellationToken)
        {
            using (var reader = await DbHelper.SelectReaderAsync(cancellationToken, "SELECT * FROM INFORMATION_SCHEMA.ROUTINES;", conn, trans))
            {
                return await DbHelper.DataReaderToAsync<DbRoutine>(cancellationToken, reader, DbRoutine.SetProperties, DbRoutine.GetNameFromInformationSchema);
            }
        }
        public static async ValueTask<IEnumerable<IDbColumn>> ListRoutineColumnsAsync(string schema, string owner, IDbConnection conn, IDbTransaction? trans, CancellationToken cancellationToken)
        {
            using (var reader = await DbHelper.SelectReaderAsync(cancellationToken, "SELECT * FROM INFORMATION_SCHEMA.ROUTINE_COLUMNS WHERE TABLE_SCHEMA = {0} AND TABLE_NAME = {1};", conn, trans, CommandType.Text, true, -1, schema, owner))
            {
                return await DbHelper.DataReaderToAsync<DbColumn>(cancellationToken, reader, DbColumn.SetProperties, DbColumn.GetNameFromInformationSchema);
            }
        }
        public static async ValueTask<IEnumerable<IDbColumn>> ListRoutineColumnsAsync(string owner, IDbConnection conn, IDbTransaction? trans, CancellationToken cancellationToken)
        {
            using (var reader = await DbHelper.SelectReaderAsync(cancellationToken, "SELECT * FROM INFORMATION_SCHEMA.ROUTINE_COLUMNS WHERE TABLE_NAME = {0};", conn, trans, CommandType.Text, true, -1, owner))
            {
                return await DbHelper.DataReaderToAsync<DbColumn>(cancellationToken, reader, DbColumn.SetProperties, DbColumn.GetNameFromInformationSchema);
            }
        }
        public static async ValueTask<IEnumerable<IDbColumn>> ListRoutineColumnsAsync(IDbConnection conn, IDbTransaction? trans, CancellationToken cancellationToken)
        {
            using (var reader = await DbHelper.SelectReaderAsync(cancellationToken, "SELECT * FROM INFORMATION_SCHEMA.ROUTINE_COLUMNS;", conn, trans, CommandType.Text, true, -1))
            {
                return await DbHelper.DataReaderToAsync<DbColumn>(cancellationToken, reader, DbColumn.SetProperties, DbColumn.GetNameFromInformationSchema);
            }
        }
        public static async ValueTask<IEnumerable<IDbParameter>> ListParametersAsync(string schema, string owner, IDbConnection conn, IDbTransaction? trans, CancellationToken cancellationToken)
        {
            using (var reader = await DbHelper.SelectReaderAsync(cancellationToken, "SELECT * FROM INFORMATION_SCHEMA.PARAMETERS WHERE SPECIFIC_SCHEMA = {0} AND SPECIFIC_NAME = {1};", conn, trans, CommandType.Text, true, -1, schema, owner))
            {
                return await DbHelper.DataReaderToAsync<DbParameter>(cancellationToken, reader, DbParameter.SetProperties, DbParameter.GetNameFromInformationSchema);
            }
        }
        public static async ValueTask<IEnumerable<IDbParameter>> ListParametersAsync(string owner, IDbConnection conn, IDbTransaction? trans, CancellationToken cancellationToken)
        {
            using (var reader = await DbHelper.SelectReaderAsync(cancellationToken, "SELECT * FROM INFORMATION_SCHEMA.PARAMETERS WHERE SPECIFIC_NAME = {0};", conn, trans, CommandType.Text, true, -1, owner))
            {
                return await DbHelper.DataReaderToAsync<DbParameter>(cancellationToken, reader, DbParameter.SetProperties, DbParameter.GetNameFromInformationSchema);
            }
        }
        public static async ValueTask<IEnumerable<IDbParameter>> ListParametersAsync(IDbConnection conn, IDbTransaction? trans, CancellationToken cancellationToken)
        {
            using (var reader = await DbHelper.SelectReaderAsync(cancellationToken, "SELECT * FROM INFORMATION_SCHEMA.PARAMETERS;", conn, trans))
            {
                return await DbHelper.DataReaderToAsync<DbParameter>(cancellationToken, reader, DbParameter.SetProperties, DbParameter.GetNameFromInformationSchema);
            }
        }
        public static IEnumerable<IDbTable> ListTables(IDbConnection conn, IDbTransaction? trans)
        {
            using (var reader = DbHelper.SelectReader("SELECT * FROM INFORMATION_SCHEMA.TABLES;", conn, trans))
            {
                return DbHelper.DataReaderTo<DbTable>(reader, DbTable.SetProperties, DbTable.GetNameFromInformationSchema).ToArray();
            }
        }
		public static IEnumerable<IDbKeyColumn> ListTableKeyColumns(string schema, string owner, IDbConnection conn, IDbTransaction? trans)
		{
			using (var reader = DbHelper.SelectReader("SELECT Constraints.CONSTRAINT_TYPE, KeyColumn.* FROM INFORMATION_SCHEMA.KEY_COLUMN_USAGE KeyColumn LEFT JOIN INFORMATION_SCHEMA.TABLE_CONSTRAINTS Constraints ON KeyColumn.CONSTRAINT_SCHEMA = Constraints.CONSTRAINT_SCHEMA AND KeyColumn.CONSTRAINT_NAME = Constraints.CONSTRAINT_NAME AND KeyColumn.TABLE_SCHEMA = Constraints.TABLE_SCHEMA AND KeyColumn.TABLE_NAME = Constraints.TABLE_NAME AND KeyColumn.TABLE_CATALOG = Constraints.TABLE_CATALOG AND KeyColumn.CONSTRAINT_CATALOG = Constraints.CONSTRAINT_CATALOG WHERE KeyColumn.TABLE_SCHEMA = {0} AND KeyColumn.TABLE_NAME = {1};", conn, trans, CommandType.Text, true, -1, schema, owner))
			{
				return DbHelper.DataReaderTo<DbKeyColumn>(reader, DbKeyColumn.SetProperties, DbKeyColumn.GetNameFromInformationSchema).ToArray();
			}
		}
		public static IEnumerable<IDbKeyColumn> ListTableKeyColumns(string owner, IDbConnection conn, IDbTransaction? trans)
		{
			using (var reader = DbHelper.SelectReader("SELECT Constraints.CONSTRAINT_TYPE, KeyColumn.* FROM INFORMATION_SCHEMA.KEY_COLUMN_USAGE KeyColumn LEFT JOIN INFORMATION_SCHEMA.TABLE_CONSTRAINTS Constraints ON KeyColumn.CONSTRAINT_SCHEMA = Constraints.CONSTRAINT_SCHEMA AND KeyColumn.CONSTRAINT_NAME = Constraints.CONSTRAINT_NAME AND KeyColumn.TABLE_SCHEMA = Constraints.TABLE_SCHEMA AND KeyColumn.TABLE_NAME = Constraints.TABLE_NAME AND KeyColumn.TABLE_CATALOG = Constraints.TABLE_CATALOG AND KeyColumn.CONSTRAINT_CATALOG = Constraints.CONSTRAINT_CATALOG WHERE KeyColumn.TABLE_NAME = {0};", conn, trans, CommandType.Text, true, -1, owner))
			{
				return DbHelper.DataReaderTo<DbKeyColumn>(reader, DbKeyColumn.SetProperties, DbKeyColumn.GetNameFromInformationSchema).ToArray();
			}
		}
		public static IEnumerable<IDbKeyColumn> ListTableKeyColumns(IDbConnection conn, IDbTransaction? trans)
		{
			using (var reader = DbHelper.SelectReader("SELECT Constraints.CONSTRAINT_TYPE, KeyColumn.* FROM INFORMATION_SCHEMA.KEY_COLUMN_USAGE KeyColumn LEFT JOIN INFORMATION_SCHEMA.TABLE_CONSTRAINTS Constraints ON KeyColumn.CONSTRAINT_SCHEMA = Constraints.CONSTRAINT_SCHEMA AND KeyColumn.CONSTRAINT_NAME = Constraints.CONSTRAINT_NAME AND KeyColumn.TABLE_SCHEMA = Constraints.TABLE_SCHEMA AND KeyColumn.TABLE_NAME = Constraints.TABLE_NAME AND KeyColumn.TABLE_CATALOG = Constraints.TABLE_CATALOG AND KeyColumn.CONSTRAINT_CATALOG = Constraints.CONSTRAINT_CATALOG;", conn, trans, CommandType.Text, true, -1))
			{
				return DbHelper.DataReaderTo<DbKeyColumn>(reader, DbKeyColumn.SetProperties, DbKeyColumn.GetNameFromInformationSchema).ToArray();
			}
		}
		public static IEnumerable<IDbColumn> ListTableColumns(string schema, string owner, IDbConnection conn, IDbTransaction? trans)
        {
            using (var reader = DbHelper.SelectReader("SELECT * FROM INFORMATION_SCHEMA.COLUMNS WHERE TABLE_SCHEMA = {0} AND TABLE_NAME = {1};", conn, trans, CommandType.Text, true, -1, schema, owner))
            {
                return DbHelper.DataReaderTo<DbColumn>(reader, DbColumn.SetProperties, DbColumn.GetNameFromInformationSchema).ToArray();
            }
        }
        public static IEnumerable<IDbColumn> ListTableColumns(string owner, IDbConnection conn, IDbTransaction? trans)
        {
            using (var reader = DbHelper.SelectReader("SELECT * FROM INFORMATION_SCHEMA.COLUMNS WHERE TABLE_NAME = {0};", conn, trans, CommandType.Text, true, -1, owner))
            {
                return DbHelper.DataReaderTo<DbColumn>(reader, DbColumn.SetProperties, DbColumn.GetNameFromInformationSchema).ToArray();
            }
        }
        public static IEnumerable<IDbColumn> ListTableColumns(IDbConnection conn, IDbTransaction? trans)
        {
            using (var reader = DbHelper.SelectReader("SELECT * FROM INFORMATION_SCHEMA.COLUMNS;", conn, trans))
            {
                return DbHelper.DataReaderTo<DbColumn>(reader, DbColumn.SetProperties, DbColumn.GetNameFromInformationSchema).ToArray();
            }
        }
        public static IEnumerable<IDbRoutine> ListRoutines(IDbConnection conn, IDbTransaction? trans)
        {
            using (var reader = DbHelper.SelectReader("SELECT * FROM INFORMATION_SCHEMA.ROUTINES;", conn, trans))
            {
                return DbHelper.DataReaderTo<DbRoutine>(reader, DbRoutine.SetProperties, DbRoutine.GetNameFromInformationSchema).ToArray();
            }
        }
        public static IEnumerable<IDbColumn> ListRoutineColumnsAsync(string schema, string owner, IDbConnection conn, IDbTransaction? trans)
        {
            using (var reader = DbHelper.SelectReader("SELECT * FROM INFORMATION_SCHEMA.ROUTINE_COLUMNS WHERE TABLE_SCHEMA = {0} AND TABLE_NAME = {1};", conn, trans, CommandType.Text, true, -1, schema, owner))
            {
                return DbHelper.DataReaderTo<DbColumn>(reader, DbColumn.SetProperties, DbColumn.GetNameFromInformationSchema).ToArray();
            }
        }
        public static IEnumerable<IDbColumn> ListRoutineColumnsAsync(string owner, IDbConnection conn, IDbTransaction? trans)
        {
            using (var reader = DbHelper.SelectReader("SELECT * FROM INFORMATION_SCHEMA.ROUTINE_COLUMNS WHERE TABLE_NAME = {0};", conn, trans, CommandType.Text, true, -1, owner))
            {
                return DbHelper.DataReaderTo<DbColumn>(reader, DbColumn.SetProperties, DbColumn.GetNameFromInformationSchema).ToArray();
            }
        }
        public static IEnumerable<IDbColumn> ListRoutineColumns(IDbConnection conn, IDbTransaction? trans)
        {
            using (var reader = DbHelper.SelectReader("SELECT * FROM INFORMATION_SCHEMA.ROUTINE_COLUMNS;", conn, trans, CommandType.Text, true, -1))
            {
                return DbHelper.DataReaderTo<DbColumn>(reader, DbColumn.SetProperties, DbColumn.GetNameFromInformationSchema).ToArray();
            }
        }
        public static IEnumerable<IDbParameter> ListParameters(string schema, string owner, IDbConnection conn, IDbTransaction? trans)
        {
            using (var reader = DbHelper.SelectReader("SELECT * FROM INFORMATION_SCHEMA.PARAMETERS WHERE SPECIFIC_SCHEMA = {0} AND SPECIFIC_NAME = {1};", conn, trans, CommandType.Text, true, -1, schema, owner))
            {
                return DbHelper.DataReaderTo<DbParameter>(reader, DbParameter.SetProperties, DbParameter.GetNameFromInformationSchema).ToArray();
            }
        }
        public static IEnumerable<IDbParameter> ListParameters(string owner, IDbConnection conn, IDbTransaction? trans)
        {
            using (var reader = DbHelper.SelectReader("SELECT * FROM INFORMATION_SCHEMA.PARAMETERS SPECIFIC_NAME = {0};", conn, trans, CommandType.Text, true, -1, owner))
            {
                return DbHelper.DataReaderTo<DbParameter>(reader, DbParameter.SetProperties, DbParameter.GetNameFromInformationSchema).ToArray();
            }
        }
        public static IEnumerable<IDbParameter> ListParameters(IDbConnection conn, IDbTransaction? trans)
        {
            using (var reader = DbHelper.SelectReader("SELECT * FROM INFORMATION_SCHEMA.PARAMETERS;", conn, trans))
            {
                return DbHelper.DataReaderTo<DbParameter>(reader, DbParameter.SetProperties, DbParameter.GetNameFromInformationSchema).ToArray();
            }
        }
    }
}
