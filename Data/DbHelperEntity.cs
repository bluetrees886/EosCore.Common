using EosCore.Common.Async;
using System;
using System.Collections.Generic;
using System.Data.Common;
using System.Data;
using System.Dynamic;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Text;
using System.Threading;
using System.Threading.Tasks;

namespace EosCore.Common.Data
{
    using DynamicObjectSet = IEnumerable<IEnumerable<dynamic>>;
    public static partial class DbHelper
    {
        private static object?[] _emptyParameters = Array.Empty<object>();
        private static IEnumerable<string> _getDataReaderFieldNames(IDataReader reader, Func<string, string> customerCollumn)
        {
            for (var i = 0; i < reader.FieldCount; i++)
            {
                yield return customerCollumn(reader.GetName(i));
            }
        }
        private static IEnumerable<object?> _getDataReaderFieldValues(IDataReader reader, string[] names, Func<string, object?, object?> customerValue)
        {
            for (int i = 0; i < names.Length; i++)
            {
                var cn = names[i];
                yield return customerValue(cn, GetNetValue(reader.GetValue(i)));
            }
        }
        private static T? _createInstance<T>(IDataReader reader, string[] names, Func<string, object?, object?> customerValue)
        {
            var fields = _getDataReaderFieldValues(reader, names, customerValue).ToArray();
            return DataInstance<T>.Create(names, fields);
        }
        private static async IAsyncEnumerable<dynamic> _currentDataReaderToObjectAsync([EnumeratorCancellation] CancellationToken cancellationToken, DbDataReader dbreader, Action<IDataReader, dynamic>? customReader, Func<string, string> customerCollumn, Func<string, object?, object?> customerValue)
        {
            while (await dbreader.ReadAsync(cancellationToken))
            {
                IDictionary<string, dynamic?> item = new ExpandoObject();
                for (int i = 0; i < dbreader.FieldCount; i++)
                {
                    var cn = dbreader.GetName(i);
                    item[customerCollumn(cn)] = customerValue(cn, GetNetValue(dbreader.GetValue(i)));
                }
                if (customReader != null)
                    customReader(dbreader, item);
                yield return item;
            }
        }
        private static async IAsyncEnumerable<dynamic> _currentDataReaderToObjectAsync([EnumeratorCancellation] CancellationToken cancellationToken, DbDataReader dbreader, Func<string, string> customerCollumn, Func<string, object?, object?> customerValue)
        {
            while (await dbreader.ReadAsync(cancellationToken))
            {
                IDictionary<string, dynamic?> item = new ExpandoObject();
                for (int i = 0; i < dbreader.FieldCount; i++)
                {
                    var cn = dbreader.GetName(i);
                    item[customerCollumn(cn)] = customerValue(cn, GetNetValue(dbreader.GetValue(i)));
                }
                yield return item;
            }
        }
        private static async IAsyncEnumerable<IAsyncEnumerable<dynamic>> _dataReaderToObjectAsync([EnumeratorCancellation] CancellationToken cancellationToken, IDataReader reader, Action<IDataReader, dynamic>? customReader = null, Func<string, string>? customerCollumn = null, Func<string, object?, object?>? customerValue = null)
        {
            if (reader is DbDataReader dbreader)
            {
                if (customerCollumn == null)
                    customerCollumn = _defaultCollumnConvert;
                if (customerValue == null)
                    customerValue = _defaultValueConvert;
                if (customReader != null)
                {
                    do
                    {
                        yield return _currentDataReaderToObjectAsync(cancellationToken, dbreader, customReader, customerCollumn, customerValue);
                    } while (await dbreader.NextResultAsync(cancellationToken));
                }
                else
                {
                    do
                    {
                        yield return _currentDataReaderToObjectAsync(cancellationToken, dbreader, customerCollumn, customerValue);
                    } while (await dbreader.NextResultAsync(cancellationToken));
                }
            }
            else
            {
                foreach (var item in DataReaderToObject(reader, customReader, customerCollumn, customerValue))
                    yield return _toAsync(item);
            }
        }
        private static async IAsyncEnumerable<T> _toAsync<T>(IEnumerable<T> items)
        {
            foreach (var item in items)
                yield return await ValueTask.FromResult(item);
        }
        public static IEnumerable<T> DataReaderTo<T>(this IDataReader reader, Func<IDataReader, T> builder)
        {
            while (reader.Read())
            {
                yield return builder(reader);
            }
        }
        public static async ValueTask<IEnumerable<T>> DataReaderToAsync<T>(this IDataReader reader, Func<IDataReader, T> builder, CancellationToken cancellationToken = default)
        {
            return await DataReaderToAsyncEnumerable(reader, builder, cancellationToken).ToArrayAsync(cancellationToken);
        }
        public static async IAsyncEnumerable<T> DataReaderToAsyncEnumerable<T>(this IDataReader reader, Func<IDataReader, T> builder, [EnumeratorCancellation] CancellationToken cancellationToken)
        {
            if (reader is DbDataReader dbreader)
            {
                while (await dbreader.ReadAsync(cancellationToken))
                {
                    var item = builder(reader);
                    yield return item;
                }
            }
            else
            {
                foreach (var item in DataReaderTo(reader, builder))
                    yield return item;
            }
        }
        public static IEnumerable<T> DataReaderTo<T>(IDataReader reader, Action<IDataReader, T>? customReader = null, Func<string, string>? customerCollumn = null, Func<string, object?, object?>? customerValue = null)
        {
            if (customerCollumn == null)
                customerCollumn = _defaultCollumnConvert;
            if (customerValue == null)
                customerValue = _defaultValueConvert;

            var names = new Lazy<string[]>(() => _getDataReaderFieldNames(reader, customerCollumn).ToArray(), LazyThreadSafetyMode.None);
            if (customReader != null)
            {
                while (reader.Read())
                {
                    var item = _createInstance<T>(reader, names.Value, customerValue);
                    if (item != null)
                    {
                        customReader(reader, item);
                        yield return item;
                    }
                }
            }
            else
            {
                while (reader.Read())
                {
                    var item = _createInstance<T>(reader, names.Value, customerValue);
                    if (item != null)
                        yield return item;
                }
            }
        }
        public static async ValueTask<IEnumerable<T>> DataReaderToAsync<T>(IDataReader reader, Action<IDataReader, T>? customReader = null, Func<string, string>? customerCollumn = null, Func<string, object?, object?>? customerValue = null)
        {
            return await DataReaderToAsync(CancellationToken.None, reader, customReader, customerCollumn, customerValue);
        }
        public static async ValueTask<IEnumerable<T>> DataReaderToAsync<T>(CancellationToken cancellationToken, IDataReader reader, Action<IDataReader, T>? customReader = null, Func<string, string>? customerCollumn = null, Func<string, object?, object?>? customerValue = null)
        {
            return await DataReaderToAsyncEnumerable(cancellationToken, reader, customReader, customerCollumn, customerValue).ToArrayAsync(cancellationToken);
        }
        public static async IAsyncEnumerable<T> DataReaderToAsyncEnumerable<T>([EnumeratorCancellation] CancellationToken cancellationToken, IDataReader reader, Action<IDataReader, T>? customReader = null, Func<string, string>? customerCollumn = null, Func<string, object?, object?>? customerValue = null)
        {
            if (reader is DbDataReader dbreader)
            {
                if (customerCollumn == null)
                    customerCollumn = _defaultCollumnConvert;
                if (customerValue == null)
                    customerValue = _defaultValueConvert;
                var names = new Lazy<string[]>(() => _getDataReaderFieldNames(reader, customerCollumn).ToArray(), LazyThreadSafetyMode.None);
                if (customReader != null)
                {
                    while (await dbreader.ReadAsync(cancellationToken))
                    {
                        var item = _createInstance<T>(reader, names.Value, customerValue);
                        if (item != null)
                        {
                            customReader(dbreader, item);
                            yield return item;
                        }
                    }
                }
                else
                {
                    while (await dbreader.ReadAsync(cancellationToken))
                    {
                        var item = _createInstance<T>(reader, names.Value, customerValue);
                        if (item != null)
                            yield return item;
                    }
                }
            }
            else
            {
                foreach (var item in DataReaderTo(reader, customReader, customerCollumn, customerValue))
                    yield return item;
            }
        }
        public static DynamicObjectSet DataReaderToObject(IDataReader reader, Action<IDataReader, dynamic>? customReader = null, Func<string, string>? customerCollumn = null, Func<string, object?, object?>? customerValue = null)
        {
            if (customerCollumn == null)
                customerCollumn = _defaultCollumnConvert;
            if (customerValue == null)
                customerValue = _defaultValueConvert;

            if (customReader != null)
            {
                do
                {
                    List<dynamic> res = new List<dynamic>();
                    while (reader.Read())
                    {
                        IDictionary<string, dynamic?> item = new ExpandoObject();
                        for (int i = 0; i < reader.FieldCount; i++)
                        {
                            var cn = reader.GetName(i);
                            item[customerCollumn(cn)] = customerValue(cn, GetNetValue(reader.GetValue(i)));
                        }
                        customReader(reader, item);
                        res.Add(item);
                    }
                    yield return res;
                } while (reader.NextResult());
            }
            else
            {
                do
                {
                    List<dynamic> res = new List<dynamic>();
                    while (reader.Read())
                    {
                        IDictionary<string, dynamic?> item = new ExpandoObject();
                        for (int i = 0; i < reader.FieldCount; i++)
                        {
                            var cn = reader.GetName(i);
                            item[customerCollumn(cn)] = customerValue(cn, GetNetValue(reader.GetValue(i)));
                        }
                        res.Add(item);
                    }
                    yield return res;
                } while (reader.NextResult());
            }
        }
        public static IAsyncEnumerable<IEnumerable<dynamic>> DataReaderToObjectAsync(IDataReader reader, Action<IDataReader, dynamic>? customReader = null, Func<string, string>? customerCollumn = null, Func<string, object?, object?>? customerValue = null)
        {
            return DataReaderToObjectAsync(CancellationToken.None, reader, customReader, customerCollumn, customerValue);
        }
        public static async IAsyncEnumerable<IEnumerable<dynamic>> DataReaderToObjectAsync([EnumeratorCancellation] CancellationToken cancellationToken, IDataReader reader, Action<IDataReader, dynamic>? customReader = null, Func<string, string>? customerCollumn = null, Func<string, object?, object?>? customerValue = null)
        {
            await foreach (var item in _dataReaderToObjectAsync(cancellationToken, reader, customReader, customerCollumn, customerValue))
            {
                yield return await item.ToArrayAsync(cancellationToken);
            }
        }
        public static IEnumerable<DataTable> DataReaderToDataTable(IDataReader reader)
        {
            do
            {
                DataTable? schemaTable = reader.GetSchemaTable();
                DataTable res;
                if (schemaTable != null)
                {
                    res = new DataTable(schemaTable.TableName, schemaTable.Namespace);
                    foreach (DataRow row in schemaTable.Rows)
                    {
                        DataColumn column = new DataColumn();
                        column.ColumnName = (string)row["ColumnName"];
                        column.DataType = (Type)row["DataType"];
                        column.AutoIncrement = (bool)row["IsAutoIncrement"];
                        res.Columns.Add(column);
                    }
                }
                else
                {
                    res = new DataTable();
                }
                while (reader.Read())
                {
                    DataRow item = res.NewRow();
                    for (int i = 0; i < reader.FieldCount; i++)
                    {
                        var cn = reader.GetName(i);
                        item[cn] = reader.GetValue(i);
                    }
                    res.Rows.Add(item);
                }
                yield return res;
            } while (reader.NextResult());
        }
        public static async IAsyncEnumerable<DataTable> DataReaderToDataTableAsync(IDataReader reader)
        {
            await foreach (var item in DataReaderToDataTableAsync(CancellationToken.None, reader))
                yield return item;
        }
        public static async IAsyncEnumerable<DataTable> DataReaderToDataTableAsync([EnumeratorCancellation] CancellationToken cancellationToken, IDataReader reader)
        {
            if (reader is DbDataReader dbreader)
            {
                do
                {
                    DataTable? schemaTable = await dbreader.GetSchemaTableAsync(cancellationToken);
                    DataTable res;
                    if (schemaTable != null)
                    {
                        res = new DataTable(schemaTable.TableName, schemaTable.Namespace);
                        foreach (DataRow row in schemaTable.Rows)
                        {
                            DataColumn column = new DataColumn();
                            column.ColumnName = (string)row["ColumnName"];
                            column.DataType = (Type)row["DataType"];
                            column.AutoIncrement = (bool)row["IsAutoIncrement"];
                            res.Columns.Add(column);
                        }
                    }
                    else
                    {
                        res = new DataTable();
                    }
                    while (await dbreader.ReadAsync(cancellationToken))
                    {
                        DataRow item = res.NewRow();
                        for (int i = 0; i < dbreader.FieldCount; i++)
                        {
                            var cn = dbreader.GetName(i);
                            item[cn] = dbreader.GetValue(i);
                        }
                        res.Rows.Add(item);
                    }
                    yield return res;
                } while (await dbreader.NextResultAsync(cancellationToken));
            }
            else
            {
                foreach (var item in DataReaderToDataTable(reader))
                    yield return item;
            }
        }
    }
}
