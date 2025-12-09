using EosCore.Common.Data;
using System;
using System.Collections.Generic;
using System.Data;
using System.Data.Common;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EosCore.Common.Data
{
    /// <summary>
    /// Sql Server 获取数据库对象的方法，这个类用于处理Sql Server早期版本，更好的方法使用<see cref="DbSchemaHelper"/>
    /// </summary>
    public static class SqlSchemaHelper
    {
        private static string _singleBbrackets(string value, char initialBracket, char closingBracket)
        {
            if (!string.IsNullOrEmpty(value) && (!value.StartsWith(initialBracket) || !value.EndsWith(closingBracket)))
            {
                return $"{initialBracket}{value}{closingBracket}";
            }
            return value;
        }
        private static string _brackets(string value, char initialBracket = '"', char closingBracket = '"')
        {
            if (!string.IsNullOrEmpty(value))
            {
                string.Join(".", value.Split('.').Select(v => _singleBbrackets(v, initialBracket, closingBracket)));
            }
            return value;
        }
        internal static string _singleUnbrackets(string value)
        {
            if (!string.IsNullOrEmpty(value))
            {
                return value.Trim('"');
            }
            return value;
        }
        internal static IEnumerable<string> _unbrackets(string value)
        {
            if (!string.IsNullOrEmpty(value))
            {
                return value.Split('.').Select(v => _singleUnbrackets(v));
            }
            return Enumerable.Empty<string>();
        }

        internal static (string? DbSchema, string dbName) _getFullName(string name)
        {
            var names = _unbrackets(name).ToArray();
            var len = names.Length;
            if (len > 1)
            {
                return (names[0], names[1]);
            }
            if (len > 0)
            {
                return (default, names[0]);
            }
            return default;
        }

        internal static string _getDatabaseProfix(string value)
        {
            if (!string.IsNullOrEmpty(value))
            {
                return $"{_brackets(value)}.";
            }
            return string.Empty;
        }
        private const string _getFunctionsSql1 = @"
select 
    {0}""sys"".""all_objects"".type AS ""TYPE"", 
	{0}""sys"".""all_objects"".name as ""NAME"", 
	{0}""sys"".""schemas"".name as ""SCHEMA"",
	{0}""sys"".""synonyms"".base_object_name AS ""BASE""
from 
    {0}""sys"".""all_objects"" join 
	{0}""sys"".""schemas"" on {0}""sys"".""all_objects"".schema_id = {0}""sys"".""schemas"".schema_id left join
	{0}""sys"".""synonyms"" on {0}""sys"".""all_objects"".type = 'SN' and {0}""sys"".""synonyms"".object_id = {0}""sys"".""all_objects"".object_id
where 
    {0}""sys"".""all_objects"".object_id > 0 and 
    {0}""sys"".""all_objects"".type in ('TF','IF','FN') and
    {0}""sys"".""all_objects"".name = @name";
        private const string _getFunctionsSql2 = @"
select 
    {0}""sys"".""all_objects"".type AS ""TYPE"", 
	{0}""sys"".""all_objects"".name as ""NAME"", 
	{0}""sys"".""schemas"".name as ""SCHEMA"",
	{0}""sys"".""synonyms"".base_object_name AS ""BASE""
from 
    {0}""sys"".""all_objects"" join 
	{0}""sys"".""schemas"" on {0}""sys"".""all_objects"".schema_id = {0}""sys"".""schemas"".schema_id left join
	{0}""sys"".""synonyms"" on {0}""sys"".""all_objects"".type = 'SN' and {0}""sys"".""synonyms"".object_id = {0}""sys"".""all_objects"".object_id
where 
    {0}""sys"".""all_objects"".object_id > 0 and 
    {0}""sys"".""all_objects"".type in ('TF','IF','FN') and
    {0}""sys"".""all_objects"".name = @name and
    {0}""sys"".""schemas"".name = @schema";
        private const string _listParametersSql1 = @"
select 
	{0}""sys"".""parameters"".name AS ""NAME"",
	{0}""sys"".""all_objects"".name AS ""FUNCTION_NAME"",
	{0}""sys"".""parameters"".max_length AS ""MAXIMUM_LENGTH"",
	{0}""sys"".""parameters"".""precision"" AS ""NUMERIC_PRECISION"",
	{0}""sys"".""parameters"".scale AS ""NUMERIC_SCALE"",
	{0}""sys"".""schemas"".name AS ""SCHEMA"",
	{0}""sys"".""types"".name AS ""DATA_TYPE"",
	CASE {0}""sys"".""parameters"".is_output WHEN 1 THEN 'YES' ELSE 'NO' END AS ""IS_OUTPUT"",
	CASE {0}""sys"".""parameters"".is_readonly WHEN 1 THEN 'YES' ELSE 'NO' END AS ""IS_READONLY"",
	CASE {0}""sys"".""parameters"".has_default_value WHEN 1 THEN 'YES' ELSE 'NO' END AS ""HAS_DEFAULTVALUE""
from 
	{0}""sys"".""parameters"" join 
	{0}""sys"".""all_objects"" on {0}""sys"".""parameters"".object_id = {0}""sys"".""all_objects"".object_id join
	{0}""sys"".""schemas"" on {0}""sys"".""all_objects"".schema_id = {0}""sys"".""schemas"".schema_id left join
	{0}""sys"".""types"" on {0}""sys"".""parameters"".user_type_id = {0}""sys"".""types"".user_type_id
where 
    {0}""sys"".""parameters"".parameter_id > 0 and
    {0}""sys"".""all_objects"".name = @name
order by
    {0}""sys"".""parameters"".""parameter_id""";
        private const string _listParametersSql2 = @"
select 
	{0}""sys"".""parameters"".name AS ""NAME"",
	{0}""sys"".""all_objects"".name AS ""FUNCTION_NAME"",
	{0}""sys"".""parameters"".max_length AS ""MAXIMUM_LENGTH"",
	{0}""sys"".""parameters"".""precision"" AS ""NUMERIC_PRECISION"",
	{0}""sys"".""parameters"".scale AS ""NUMERIC_SCALE"",
	{0}""sys"".""schemas"".name AS ""SCHEMA"",
	{0}""sys"".""types"".name AS ""DATA_TYPE"",
	CASE {0}""sys"".""parameters"".is_output WHEN 1 THEN 'YES' ELSE 'NO' END AS ""IS_OUTPUT"",
	CASE {0}""sys"".""parameters"".is_readonly WHEN 1 THEN 'YES' ELSE 'NO' END AS ""IS_READONLY"",
	CASE {0}""sys"".""parameters"".has_default_value WHEN 1 THEN 'YES' ELSE 'NO' END AS ""HAS_DEFAULTVALUE""
from 
	{0}""sys"".""parameters"" join 
	{0}""sys"".""all_objects"" on {0}""sys"".""parameters"".object_id = {0}""sys"".""all_objects"".object_id join
	{0}""sys"".""schemas"" on {0}""sys"".""all_objects"".schema_id = {0}""sys"".""schemas"".schema_id left join
	{0}""sys"".""types"" on {0}""sys"".""parameters"".user_type_id = {0}""sys"".""types"".user_type_id
where 
    {0}""sys"".""parameters"".parameter_id > 0 and
    {0}""sys"".""all_objects"".name = @name and
    {0}""sys"".""schemas"".name = @schema
order by
    {0}""sys"".""parameters"".""parameter_id""";
        private const string _listColumnsSql1 = @"
select 
	{0}""sys"".""columns"".name AS ""NAME"",
	{0}""sys"".""all_objects"".name AS ""FUNCTION_NAME"",
	{0}""sys"".""columns"".max_length AS ""MAXIMUM_LENGTH"",
	{0}""sys"".""columns"".""precision"" AS ""NUMERIC_PRECISION"",
	{0}""sys"".""columns"".scale AS ""NUMERIC_SCALE"",
	{0}""sys"".""schemas"".name AS ""SCHEMA"",
	{0}""sys"".""types"".name AS ""DATA_TYPE"",
	CASE {0}""sys"".""columns"".is_hidden WHEN 1 THEN 'YES' ELSE 'NO' END AS ""IS_ISHIDDEN"",
	CASE {0}""sys"".""columns"".is_masked WHEN 1 THEN 'YES' ELSE 'NO' END AS ""IS_MASKED"",
	CASE {0}""sys"".""columns"".is_nullable WHEN 1 THEN 'YES' ELSE 'NO' END AS ""IS_NULLABLE"",
	CASE {0}""sys"".""columns"".is_identity WHEN 1 THEN 'YES' ELSE 'NO' END AS ""IS_IDENTITY"",
	CASE {0}""sys"".""columns"".is_computed WHEN 1 THEN 'YES' ELSE 'NO' END AS ""IS_COMPUTED"",
	CASE {0}""sys"".""columns"".is_filestream WHEN 1 THEN 'YES' ELSE 'NO' END AS ""IS_FILESTREAM"",
	CASE {0}""sys"".""columns"".is_rowguidcol WHEN 1 THEN 'YES' ELSE 'NO' END AS ""IS_ROWGUIDCOL"",
	CASE {0}""sys"".""columns"".is_replicated WHEN 1 THEN 'YES' ELSE 'NO' END AS ""IS_REPLICATED""
from 
	{0}""sys"".""columns"" join 
	{0}""sys"".""all_objects"" on {0}""sys"".""columns"".object_id = {0}""sys"".""all_objects"".object_id join
	{0}""sys"".""schemas"" on {0}""sys"".""all_objects"".schema_id = {0}""sys"".""schemas"".schema_id left join
	{0}""sys"".""types"" on {0}""sys"".""columns"".user_type_id = {0}""sys"".""types"".user_type_id
where 
    {0}""sys"".""columns"".column_id > 0 and
    {0}""sys"".""all_objects"".name = @name
order by
    {0}""sys"".""columns"".""column_id""";
        private const string _listColumnsSql2 = @"
select 
	{0}""sys"".""columns"".name AS ""NAME"",
	{0}""sys"".""all_objects"".name AS ""FUNCTION_NAME"",
	{0}""sys"".""columns"".max_length AS ""MAXIMUM_LENGTH"",
	{0}""sys"".""columns"".""precision"" AS ""NUMERIC_PRECISION"",
	{0}""sys"".""columns"".scale AS ""NUMERIC_SCALE"",
	{0}""sys"".""schemas"".name AS ""SCHEMA"",
	{0}""sys"".""types"".name AS ""DATA_TYPE"",
	CASE {0}""sys"".""columns"".is_hidden WHEN 1 THEN 'YES' ELSE 'NO' END AS ""IS_ISHIDDEN"",
	CASE {0}""sys"".""columns"".is_masked WHEN 1 THEN 'YES' ELSE 'NO' END AS ""IS_MASKED"",
	CASE {0}""sys"".""columns"".is_nullable WHEN 1 THEN 'YES' ELSE 'NO' END AS ""IS_NULLABLE"",
	CASE {0}""sys"".""columns"".is_identity WHEN 1 THEN 'YES' ELSE 'NO' END AS ""IS_IDENTITY"",
	CASE {0}""sys"".""columns"".is_computed WHEN 1 THEN 'YES' ELSE 'NO' END AS ""IS_COMPUTED"",
	CASE {0}""sys"".""columns"".is_filestream WHEN 1 THEN 'YES' ELSE 'NO' END AS ""IS_FILESTREAM"",
	CASE {0}""sys"".""columns"".is_rowguidcol WHEN 1 THEN 'YES' ELSE 'NO' END AS ""IS_ROWGUIDCOL"",
	CASE {0}""sys"".""columns"".is_replicated WHEN 1 THEN 'YES' ELSE 'NO' END AS ""IS_REPLICATED""
from 
	{0}""sys"".""columns"" join 
	{0}""sys"".""all_objects"" on {0}""sys"".""columns"".object_id = {0}""sys"".""all_objects"".object_id join
	{0}""sys"".""schemas"" on {0}""sys"".""all_objects"".schema_id = {0}""sys"".""schemas"".schema_id left join
	{0}""sys"".""types"" on {0}""sys"".""columns"".user_type_id = {0}""sys"".""types"".user_type_id
where 
    {0}""sys"".""columns"".column_id > 0 and
    {0}""sys"".""all_objects"".name = @name and
    {0}""sys"".""schemas"".name = @schema
order by
    {0}""sys"".""columns"".""column_id""";
        private const string _listObjectsSql = @"
select 
    {0}""sys"".""all_objects"".type AS ""TYPE"", 
	{0}""sys"".""all_objects"".name as ""NAME"", 
	{0}""sys"".""schemas"".name as ""SCHEMA"",
	{0}""sys"".""synonyms"".base_object_name AS ""BASE""
from 
    {0}""sys"".""all_objects"" join 
	{0}""sys"".""schemas"" on {0}""sys"".""all_objects"".schema_id = {0}""sys"".""schemas"".schema_id left join
	{0}""sys"".""synonyms"" on {0}""sys"".""all_objects"".type = 'SN' and {0}""sys"".""synonyms"".object_id = {0}""sys"".""all_objects"".object_id
where 
    {0}""sys"".""all_objects"".object_id > 0 and 
    {0}""sys"".""all_objects"".type in ('U','V','SN','TF','IF','FN')";

        public static readonly IEnumerable<string> FunctionType = new string[] { "TF", "IF", "FN" };
        public static readonly IEnumerable<string> TableType = new string[] { "U", "V" };
        public static readonly IEnumerable<string> SynonymsType = new string[] { "SN" };

        public static IEnumerable<dynamic> ListParameters(IDbConnection conn, IDbTransaction? trans, string databaseName, string name)
        {
            var dbProfix = _getDatabaseProfix(databaseName);
            var fullName = _getFullName(name);
            KeyValuePair<string, object?> paraDbName = new KeyValuePair<string, object?>("@name", fullName.dbName);
            IEnumerable<dynamic>? rows;
            if (string.IsNullOrEmpty(fullName.DbSchema))
            {
                rows = (DbHelper.SelectObject(
                    string.Format(_listParametersSql1, dbProfix),
                    conn,
                    trans,
                    CommandType.Text, false, DbHelper.DefaultTimeOut, paraDbName)).FirstOrDefault();
            }
            else
            {
                KeyValuePair<string, object?> paraDbSchema = new KeyValuePair<string, object?>("@schema", fullName.DbSchema);
                rows = (DbHelper.SelectObject(
                    string.Format(_listParametersSql2, dbProfix),
                    conn,
                    trans,
                    CommandType.Text, false, DbHelper.DefaultTimeOut, paraDbName, paraDbSchema)).FirstOrDefault();
            }
            if (rows != null)
            {
                foreach (dynamic row in rows)
                {
                    row.DATABASE_NAME = databaseName;
                    yield return row;
                }
            }
        }
        public static async ValueTask<IEnumerable<dynamic>> ListParametersAsync(IDbConnection conn, IDbTransaction? trans, string databaseName, string name)
        {
            var dbProfix = _getDatabaseProfix(databaseName);
            var fullName = _getFullName(name);
            KeyValuePair<string, object?> paraDbName = new KeyValuePair<string, object?>("@name", fullName.dbName);
            IEnumerable<dynamic> rows;
            if (string.IsNullOrEmpty(fullName.DbSchema))
            {
                rows = (await DbHelper.SelectObjectAsync(
                    string.Format(_listParametersSql1, dbProfix),
                    conn,
                    trans,
                    CommandType.Text, false, DbHelper.DefaultTimeOut, paraDbName)).First();
            }
            else
            {
                KeyValuePair<string, object?> paraDbSchema = new KeyValuePair<string, object?>("@schema", fullName.DbSchema);
                rows = (await DbHelper.SelectObjectAsync(
                    string.Format(_listParametersSql2, dbProfix),
                    conn,
                    trans,
                    CommandType.Text, false, DbHelper.DefaultTimeOut, paraDbName, paraDbSchema)).First();
            }
            foreach (dynamic row in rows)
            {
                row.DATABASE_NAME = databaseName;
            }
            return rows;
        }
        public static IEnumerable<dynamic> ListObjects(IDbConnection conn, IDbTransaction? trans, string databaseName)
        {
            var dbProfix = _getDatabaseProfix(databaseName);
            IEnumerable<dynamic>? rows = (DbHelper.SelectObject(string.Format(_listObjectsSql, dbProfix), conn, trans, CommandType.Text, false)).FirstOrDefault();
            if (rows != null)
            {
                foreach (dynamic row in rows)
                {
                    row.DATABASE_NAME = databaseName;
                    string baseObject = row.BASE;
                    string type = row.TYPE;
                    if (FunctionType.Contains(type))
                    {
                        row.IS_FUNCTION = "YES";
                    }
                    else if (TableType.Contains(type))
                    {
                        row.IS_FUNCTION = "NO";
                    }
                    else if (SynonymsType.Contains(type))
                    {
                        if (!string.IsNullOrEmpty(baseObject))
                        {
                            string[] bss = baseObject.Split('.');
                            row.IS_FUNCTION = "NO";
                            row.BASE_DATABASE_NAME = bss.FirstOrDefault();
                            row.BASE_SCHEMA = bss.Skip(1).FirstOrDefault();
                            row.BASE_NAME = bss.Skip(2).FirstOrDefault();
                        }
                    }
                    yield return row;
                }
            }
        }
        public static async ValueTask<IEnumerable<dynamic>> ListObjectsAsync(IDbConnection conn, IDbTransaction? trans, string databaseName)
        {
            var dbProfix = _getDatabaseProfix(databaseName);
            IEnumerable<dynamic> rows = (await DbHelper.SelectObjectAsync(string.Format(_listObjectsSql, dbProfix), conn, trans, CommandType.Text, false)).First();
            foreach (dynamic row in rows)
            {
                row.DATABASE_NAME = databaseName;
                string baseObject = row.BASE;
                string type = row.TYPE;
                if (FunctionType.Contains(type))
                {
                    row.IS_FUNCTION = "YES";
                }
                else if (TableType.Contains(type))
                {
                    row.IS_FUNCTION = "NO";
                }
                else if (SynonymsType.Contains(type))
                {
                    if (!string.IsNullOrEmpty(baseObject))
                    {
                        string[] bss = baseObject.Split('.');
                        row.IS_FUNCTION = "NO";
                        row.BASE_DATABASE_NAME = bss.FirstOrDefault();
                        row.BASE_SCHEMA = bss.Skip(1).FirstOrDefault();
                        row.BASE_NAME = bss.Skip(2).FirstOrDefault();
                    }
                }
            }
            return rows;
        }
        public static IEnumerable<dynamic> ListColumns(IDbConnection conn, IDbTransaction? trans, string databaseName, string name)
        {
            var dbProfix = _getDatabaseProfix(databaseName);
            var fullName = _getFullName(name);
            KeyValuePair<string, object?> paraDbName = new KeyValuePair<string, object?>("@name", fullName.dbName);
            IEnumerable<dynamic>? rows;
            if (string.IsNullOrEmpty(fullName.DbSchema))
            {
                rows = (DbHelper.SelectObject(
                    string.Format(_listColumnsSql1, dbProfix),
                    conn,
                    trans,
                    CommandType.Text, false, DbHelper.DefaultTimeOut, paraDbName)).FirstOrDefault();
            }
            else
            {
                KeyValuePair<string, object?> paraDbSchema = new KeyValuePair<string, object?>("@schema", fullName.DbSchema);
                rows = (DbHelper.SelectObject(
                    string.Format(_listParametersSql2, dbProfix),
                    conn,
                    trans,
                    CommandType.Text, false, DbHelper.DefaultTimeOut, paraDbName, paraDbSchema)).FirstOrDefault();
            }
            if (rows != null)
            {
                foreach (dynamic row in rows)
                {
                    row.DATABASE_NAME = databaseName;
                    yield return row;
                }
            }
        }
        public static async ValueTask<IEnumerable<dynamic>> ListColumnsAsync(IDbConnection conn, IDbTransaction? trans, string databaseName, string name)
        {
            var dbProfix = _getDatabaseProfix(databaseName);
            var fullName = _getFullName(name);
            KeyValuePair<string, object?> paraDbName = new KeyValuePair<string, object?>("@name", fullName.dbName);
            IEnumerable<dynamic> rows;
            if (string.IsNullOrEmpty(fullName.DbSchema))
            {
                rows = (await DbHelper.SelectObjectAsync(
                    string.Format(_listColumnsSql2, dbProfix),
                    conn,
                    trans,
                    CommandType.Text, false, DbHelper.DefaultTimeOut, paraDbName)).First();
            }
            else
            {
                KeyValuePair<string, object?> paraDbSchema = new KeyValuePair<string, object?>("@schema", fullName.DbSchema);
                rows = (await DbHelper.SelectObjectAsync(
                    string.Format(_listParametersSql2, dbProfix),
                    conn,
                    trans,
                    CommandType.Text, false, DbHelper.DefaultTimeOut, paraDbName, paraDbSchema)).First();
            }
            foreach (dynamic row in rows)
            {
                row.DATABASE_NAME = databaseName;
            }
            return rows;
        }

        public static dynamic? GetFunction(IDbConnection conn, IDbTransaction? trans, string databaseName, string name)
        {
            var dbProfix = _getDatabaseProfix(databaseName);
            var fullName = _getFullName(name);
            KeyValuePair<string, object?> paraDbName = new KeyValuePair<string, object?>("@name", fullName.dbName);
            dynamic? row;
            if (string.IsNullOrEmpty(fullName.DbSchema))
            {
                row = (DbHelper.SelectObject(string.Format(_getFunctionsSql1, dbProfix), conn, trans, CommandType.Text, false, DbHelper.DefaultTimeOut, paraDbName)).FirstOrDefault()?.FirstOrDefault();
            }
            else
            {
                KeyValuePair<string, object?> paraDbSchema = new KeyValuePair<string, object?>("@schema", fullName.DbSchema);
                row = (DbHelper.SelectObject(string.Format(_getFunctionsSql2, dbProfix), conn, trans, CommandType.Text, false, DbHelper.DefaultTimeOut, paraDbName, paraDbSchema)).FirstOrDefault()?.FirstOrDefault();
            }
            if (row != null)
            {
                row.DATABASE_NAME = databaseName;
                row.IS_FUNCTION = "YES";
            }
            return row;
        }
        public static async ValueTask<dynamic?> GetFunctionAsync(IDbConnection conn, IDbTransaction? trans, string databaseName, string name)
        {
            var dbProfix = _getDatabaseProfix(databaseName);
            var fullName = _getFullName(name);
            KeyValuePair<string, object?> paraDbName = new KeyValuePair<string, object?>("@name", fullName.dbName);
            dynamic? row;
            if (string.IsNullOrEmpty(fullName.DbSchema))
            {
                row = (await DbHelper.SelectObjectAsync(string.Format(_getFunctionsSql1, dbProfix), conn, trans, CommandType.Text, false, DbHelper.DefaultTimeOut, paraDbName)).First().FirstOrDefault();
            }
            else
            {
                KeyValuePair<string, object?> paraDbSchema = new KeyValuePair<string, object?>("@schema", fullName.DbSchema);
                row = (await DbHelper.SelectObjectAsync(string.Format(_getFunctionsSql2, dbProfix), conn, trans, CommandType.Text, false, DbHelper.DefaultTimeOut, paraDbName, paraDbSchema)).First().FirstOrDefault();
            }
            if (row != null)
            {
                row.DATABASE_NAME = databaseName;
                row.IS_FUNCTION = "YES";
            }
            return row;
        }
    }
}
