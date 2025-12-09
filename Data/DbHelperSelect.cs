using EosCore.Common.Async;
using System;
using System.Collections.Generic;
using System.Data;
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
        public static DynamicObjectSet SelectObject(string sql, IDbConnection conn, IDbTransaction? trans, CommandType type = CommandType.Text, bool recompile = true, int timeOut = DefaultTimeOut, params object?[] ps)
        {
            using (var reader = SelectReader(sql, conn, trans, type, recompile, timeOut, ps))
            {
                //此处需要使用迭代器返回，DataReaderToObject内部是迭代器，如直接返回DataReaderToObject的迭代器，那么reader会提前dispose导致异常发生
                foreach (var item in DataReaderToObject(reader))
                    yield return item;
            }
        }
        public static async ValueTask<DynamicObjectSet> SelectObjectAsync(string sql, IDbConnection conn, IDbTransaction? trans, CommandType type = CommandType.Text, bool recompile = true, int timeOut = DefaultTimeOut, params object?[] ps)
        {
            return await SelectObjectAsync(CancellationToken.None, sql, conn, trans, type, recompile, timeOut, ps);
        }
        public static async ValueTask<DynamicObjectSet> SelectObjectAsync(CancellationToken cancellationToken, string sql, IDbConnection conn, IDbTransaction? trans, CommandType type = CommandType.Text, bool recompile = true, int timeOut = DefaultTimeOut, params object?[] ps)
        {
            using (var reader = await SelectReaderAsync(cancellationToken, sql, conn, trans, type, recompile, timeOut, ps))
            {
                //此处需要使用迭代器返回，DataReaderToObject内部是迭代器，如直接返回DataReaderToObject的迭代器，那么reader会提前dispose导致异常发生，但异步方法没办法使用迭代器返回，只能先把迭代结果保存到数组后直接返回
                return await DataReaderToObjectAsync(cancellationToken, reader).ToArrayAsync(cancellationToken);
            }
        }
        public static DynamicObjectSet SelectObjectFormat(FormattableString sql, IDbConnection conn, IDbTransaction? trans, CommandType type = CommandType.Text, bool recompile = true, int timeOut = DefaultTimeOut)
        {
            using (IDataReader reader = SelectReaderFormat(sql, conn, trans, type, recompile, timeOut))
            {
                //此处需要使用迭代器返回，DataReaderToObject内部是迭代器，如直接返回DataReaderToObject的迭代器，那么reader会提前dispose导致异常发生
                foreach (var item in DataReaderToObject(reader))
                    yield return item;
            }
        }
        public static async ValueTask<DynamicObjectSet> SelectObjectFormatAsync(FormattableString sql, IDbConnection conn, IDbTransaction? trans, CommandType type = CommandType.Text, bool recompile = true, int timeOut = DefaultTimeOut)
        {
            return await SelectObjectFormatAsync(CancellationToken.None, sql, conn, trans, type, recompile, timeOut);
        }
        public static async ValueTask<DynamicObjectSet> SelectObjectFormatAsync(CancellationToken cancellationToken, FormattableString sql, IDbConnection conn, IDbTransaction? trans, CommandType type = CommandType.Text, bool recompile = true, int timeOut = DefaultTimeOut)
        {
            using (var reader = await SelectReaderFormatAsync(cancellationToken, sql, conn, trans, type, recompile, timeOut))
            {
                //此处需要使用迭代器返回，DataReaderToObject内部是迭代器，如直接返回DataReaderToObject的迭代器，那么reader会提前dispose导致异常发生，但异步方法没办法使用迭代器返回，只能先把迭代结果保存到数组后直接返回
                return await DataReaderToObjectAsync(cancellationToken, reader).ToArrayAsync(cancellationToken);
            }
        }
        public static DynamicObjectSet SelectObjectWithDbParameters(string sql, IDbConnection conn, IDbTransaction? trans, CommandType type = CommandType.Text, bool recompile = true, int timeOut = DefaultTimeOut, params IDbDataParameter?[] ps)
        {
            using (IDataReader reader = SelectReaderWithDbParameters(sql, conn, trans, type, recompile, timeOut, ps))
            {
                //此处需要使用迭代器返回，DataReaderToObject内部是迭代器，如直接返回DataReaderToObject的迭代器，那么reader会提前dispose导致异常发生
                foreach (var item in DataReaderToObject(reader))
                    yield return item;
            }
        }
        public static async ValueTask<DynamicObjectSet> SelectObjectWithDbParametersAsync(string sql, IDbConnection conn, IDbTransaction? trans, CommandType type = CommandType.Text, bool recompile = true, int timeOut = DefaultTimeOut, params IDbDataParameter?[] ps)
        {
            return await SelectObjectWithDbParametersAsync(CancellationToken.None, sql, conn, trans, type, recompile, timeOut, ps);
        }
        public static async ValueTask<DynamicObjectSet> SelectObjectWithDbParametersAsync(CancellationToken cancellationToken, string sql, IDbConnection conn, IDbTransaction? trans, CommandType type = CommandType.Text, bool recompile = true, int timeOut = DefaultTimeOut, params IDbDataParameter?[] ps)
        {
            using (var reader = await SelectReaderWithDbParametersAsync(cancellationToken, sql, conn, trans, type, recompile, timeOut, ps))
            {
                //此处需要使用迭代器返回，DataReaderToObject内部是迭代器，如直接返回DataReaderToObject的迭代器，那么reader会提前dispose导致异常发生，但异步方法没办法使用迭代器返回，只能先把迭代结果保存到数组后直接返回
                return await DataReaderToObjectAsync(cancellationToken, reader).ToArrayAsync(cancellationToken);
            }
        }
        public static DynamicObjectSet SelectObjectWithDbParametersCustomReader(string sql, IDbConnection conn, IDbTransaction? trans, CommandType type = CommandType.Text, Action<IDataReader, dynamic>? customReader = null, bool recompile = true, int timeOut = DefaultTimeOut, params IDbDataParameter?[] ps)
        {
            using (IDataReader reader = SelectReaderWithDbParameters(sql, conn, trans, type, recompile, timeOut, ps))
            {
                //此处需要使用迭代器返回，DataReaderToObject内部是迭代器，如直接返回DataReaderToObject的迭代器，那么reader会提前dispose导致异常发生
                foreach (var item in DataReaderToObject(reader, customReader))
                    yield return item;
            }
        }
        public static async ValueTask<DynamicObjectSet> SelectObjectWithDbParametersCustomReaderAsync(string sql, IDbConnection conn, IDbTransaction? trans, CommandType type = CommandType.Text, Action<IDataReader, dynamic>? customReader = null, bool recompile = true, int timeOut = DefaultTimeOut, params IDbDataParameter?[] ps)
        {
            return await SelectObjectWithDbParametersCustomReaderAsync(CancellationToken.None, sql, conn, trans, type, customReader, recompile, timeOut, ps);
        }
        public static async ValueTask<DynamicObjectSet> SelectObjectWithDbParametersCustomReaderAsync(CancellationToken cancellationToken, string sql, IDbConnection conn, IDbTransaction? trans, CommandType type = CommandType.Text, Action<IDataReader, dynamic>? customReader = null, bool recompile = true, int timeOut = DefaultTimeOut, params IDbDataParameter?[] ps)
        {
            using (var reader = await SelectReaderWithDbParametersAsync(cancellationToken, sql, conn, trans, type, recompile, timeOut, ps))
            {
                //此处需要使用迭代器返回，DataReaderToObject内部是迭代器，如直接返回DataReaderToObject的迭代器，那么reader会提前dispose导致异常发生，但异步方法没办法使用迭代器返回，只能先把迭代结果保存到数组后直接返回
                return await DataReaderToObjectAsync(cancellationToken, reader, customReader).ToArrayAsync(cancellationToken);
            }
        }
        public static DynamicObjectSet SelectObjectCustomReader(string sql, IDbConnection conn, IDbTransaction? trans, CommandType type = CommandType.Text, Action<IDataReader, dynamic>? customReader = null, bool recompile = true, int timeOut = DefaultTimeOut, params object?[] ps)
        {
            using (var reader = SelectReader(sql, conn, trans, type, recompile, timeOut, ps))
            {
                //此处需要使用迭代器返回，DataReaderToObject内部是迭代器，如直接返回DataReaderToObject的迭代器，那么reader会提前dispose导致异常发生
                foreach (var item in DataReaderToObject(reader, customReader))
                    yield return item;
            }
        }
        public static async ValueTask<DynamicObjectSet> SelectObjectCustomReaderAsync(string sql, IDbConnection conn, IDbTransaction? trans, CommandType type = CommandType.Text, Action<IDataReader, dynamic>? customReader = null, bool recompile = true, int timeOut = DefaultTimeOut, params object?[] ps)
        {
            return await SelectObjectCustomReaderAsync(CancellationToken.None, sql, conn, trans, type, customReader, recompile, timeOut, ps);
        }
        public static async ValueTask<DynamicObjectSet> SelectObjectCustomReaderAsync(CancellationToken cancellationToken, string sql, IDbConnection conn, IDbTransaction? trans, CommandType type = CommandType.Text, Action<IDataReader, dynamic>? customReader = null, bool recompile = true, int timeOut = DefaultTimeOut, params object?[] ps)
        {
            using (var reader = await SelectReaderAsync(cancellationToken, sql, conn, trans, type, recompile, timeOut, ps))
            {
                //此处需要使用迭代器返回，DataReaderToObject内部是迭代器，如直接返回DataReaderToObject的迭代器，那么reader会提前dispose导致异常发生，但异步方法没办法使用迭代器返回，只能先把迭代结果保存到数组后直接返回
                return await DataReaderToObjectAsync(cancellationToken, reader, customReader).ToArrayAsync(cancellationToken);
            }
        }

        public static IEnumerable<T> Select<T>(string sql, IDbConnection conn, IDbTransaction? trans, CommandType type = CommandType.Text, bool recompile = true, int timeOut = DefaultTimeOut, params object?[] ps)
        {
            using (var reader = SelectReader(sql, conn, trans, type, recompile, timeOut, ps))
            {
                //此处需要使用迭代器返回，DataReaderToObject内部是迭代器，如直接返回DataReaderToObject的迭代器，那么reader会提前dispose导致异常发生
                foreach (var item in DataReaderTo<T>(reader))
                    yield return item;
            }
        }
        public static async ValueTask<IEnumerable<T>> SelectAsync<T>(string sql, IDbConnection conn, IDbTransaction? trans, CommandType type = CommandType.Text, bool recompile = true, int timeOut = DefaultTimeOut, params object?[] ps)
        {
            return await SelectAsync<T>(CancellationToken.None, sql, conn, trans, type, recompile, timeOut, ps);
        }
        public static async ValueTask<IEnumerable<T>> SelectAsync<T>(CancellationToken cancellationToken, string sql, IDbConnection conn, IDbTransaction? trans, CommandType type = CommandType.Text, bool recompile = true, int timeOut = DefaultTimeOut, params object?[] ps)
        {
            using (var reader = await SelectReaderAsync(cancellationToken, sql, conn, trans, type, recompile, timeOut, ps))
            {
                //此处需要使用迭代器返回，DataReaderToObject内部是迭代器，如直接返回DataReaderToObject的迭代器，那么reader会提前dispose导致异常发生，但异步方法没办法使用迭代器返回，只能先把迭代结果保存到数组后直接返回
                return await DataReaderToAsync<T>(cancellationToken, reader);
            }
        }
        public static IEnumerable<T> SelectFormat<T>(FormattableString sql, IDbConnection conn, IDbTransaction? trans, CommandType type = CommandType.Text, bool recompile = true, int timeOut = DefaultTimeOut)
        {
            using (IDataReader reader = SelectReaderFormat(sql, conn, trans, type, recompile, timeOut))
            {
                //此处需要使用迭代器返回，DataReaderToObject内部是迭代器，如直接返回DataReaderToObject的迭代器，那么reader会提前dispose导致异常发生
                foreach (var item in DataReaderTo<T>(reader))
                    yield return item;
            }
        }
        public static async ValueTask<IEnumerable<T>> SelectFormatAsync<T>(FormattableString sql, IDbConnection conn, IDbTransaction? trans, CommandType type = CommandType.Text, bool recompile = true, int timeOut = DefaultTimeOut)
        {
            return await SelectFormatAsync<T>(CancellationToken.None, sql, conn, trans, type, recompile, timeOut);
        }
        public static async ValueTask<IEnumerable<T>> SelectFormatAsync<T>(CancellationToken cancellationToken, FormattableString sql, IDbConnection conn, IDbTransaction? trans, CommandType type = CommandType.Text, bool recompile = true, int timeOut = DefaultTimeOut)
        {
            using (var reader = await SelectReaderFormatAsync(cancellationToken, sql, conn, trans, type, recompile, timeOut))
            {
                //此处需要使用迭代器返回，DataReaderToObject内部是迭代器，如直接返回DataReaderToObject的迭代器，那么reader会提前dispose导致异常发生，但异步方法没办法使用迭代器返回，只能先把迭代结果保存到数组后直接返回
                return await DataReaderToAsync<T>(cancellationToken, reader);
            }
        }
        public static IEnumerable<T> SelectWithDbParameters<T>(string sql, IDbConnection conn, IDbTransaction? trans, CommandType type = CommandType.Text, bool recompile = true, int timeOut = DefaultTimeOut, params IDbDataParameter?[] ps)
        {
            using (IDataReader reader = SelectReaderWithDbParameters(sql, conn, trans, type, recompile, timeOut, ps))
            {
                //此处需要使用迭代器返回，DataReaderToObject内部是迭代器，如直接返回DataReaderToObject的迭代器，那么reader会提前dispose导致异常发生
                foreach (var item in DataReaderTo<T>(reader))
                    yield return item;
            }
        }
        public static async ValueTask<IEnumerable<T>> SelectWithDbParametersAsync<T>(string sql, IDbConnection conn, IDbTransaction? trans, CommandType type = CommandType.Text, bool recompile = true, int timeOut = DefaultTimeOut, params IDbDataParameter?[] ps)
        {
            return await SelectWithDbParametersAsync<T>(CancellationToken.None, sql, conn, trans, type, recompile, timeOut, ps);
        }
        public static async ValueTask<IEnumerable<T>> SelectWithDbParametersAsync<T>(CancellationToken cancellationToken, string sql, IDbConnection conn, IDbTransaction? trans, CommandType type = CommandType.Text, bool recompile = true, int timeOut = DefaultTimeOut, params IDbDataParameter?[] ps)
        {
            using (var reader = await SelectReaderWithDbParametersAsync(cancellationToken, sql, conn, trans, type, recompile, timeOut, ps))
            {
                //此处需要使用迭代器返回，DataReaderToObject内部是迭代器，如直接返回DataReaderToObject的迭代器，那么reader会提前dispose导致异常发生，但异步方法没办法使用迭代器返回，只能先把迭代结果保存到数组后直接返回
                return await DataReaderToAsync<T>(cancellationToken, reader);
            }
        }
        public static IAsyncEnumerable<T> SelectEnumerableWithDbParametersAsync<T>(string sql, IDbConnection conn, IDbTransaction? trans, CommandType type = CommandType.Text, bool recompile = true, int timeOut = DefaultTimeOut, params IDbDataParameter?[] ps)
        {
            return SelectEnumerableWithDbParametersAsync<T>(CancellationToken.None, sql, conn, trans, type, recompile, timeOut, ps);
        }
        public static async IAsyncEnumerable<T> SelectEnumerableWithDbParametersAsync<T>([EnumeratorCancellation] CancellationToken cancellationToken, string sql, IDbConnection conn, IDbTransaction? trans, CommandType type = CommandType.Text, bool recompile = true, int timeOut = DefaultTimeOut, params IDbDataParameter?[] ps)
        {
            using (var reader = await SelectReaderWithDbParametersAsync(cancellationToken, sql, conn, trans, type, recompile, timeOut, ps))
            {
                //此处需要使用迭代器返回，DataReaderToObject内部是迭代器，如直接返回DataReaderToObject的迭代器，那么reader会提前dispose导致异常发生，但异步方法没办法使用迭代器返回，只能先把迭代结果保存到数组后直接返回
                await foreach (var item in DataReaderToAsyncEnumerable<T>(cancellationToken, reader))
                    yield return item;
            }
        }

        public static IEnumerable<T> SelectWithDbParametersCustomReader<T>(string sql, IDbConnection conn, IDbTransaction? trans, CommandType type = CommandType.Text, Action<IDataReader, T>? customReader = null, bool recompile = true, int timeOut = DefaultTimeOut, params IDbDataParameter?[] ps)
        {
            using (IDataReader reader = SelectReaderWithDbParameters(sql, conn, trans, type, recompile, timeOut, ps))
            {
                //此处需要使用迭代器返回，DataReaderToObject内部是迭代器，如直接返回DataReaderToObject的迭代器，那么reader会提前dispose导致异常发生
                foreach (var item in DataReaderTo(reader, customReader))
                    yield return item;
            }
        }
        public static async ValueTask<IEnumerable<T>> SelectWithDbParametersCustomReaderAsync<T>(string sql, IDbConnection conn, IDbTransaction? trans, CommandType type = CommandType.Text, Action<IDataReader, T>? customReader = null, bool recompile = true, int timeOut = DefaultTimeOut, params IDbDataParameter?[] ps)
        {
            return await SelectWithDbParametersCustomReaderAsync(CancellationToken.None, sql, conn, trans, type, customReader, recompile, timeOut, ps);
        }
        public static async ValueTask<IEnumerable<T>> SelectWithDbParametersCustomReaderAsync<T>(CancellationToken cancellationToken, string sql, IDbConnection conn, IDbTransaction? trans, CommandType type = CommandType.Text, Action<IDataReader, T>? customReader = null, bool recompile = true, int timeOut = DefaultTimeOut, params IDbDataParameter?[] ps)
        {
            using (var reader = await SelectReaderWithDbParametersAsync(cancellationToken, sql, conn, trans, type, recompile, timeOut, ps))
            {
                //此处需要使用迭代器返回，DataReaderToObject内部是迭代器，如直接返回DataReaderToObject的迭代器，那么reader会提前dispose导致异常发生，但异步方法没办法使用迭代器返回，只能先把迭代结果保存到数组后直接返回
                return await DataReaderToAsync(cancellationToken, reader, customReader);
            }
        }
        public static IEnumerable<T> SelectCustomReader<T>(string sql, IDbConnection conn, IDbTransaction? trans, CommandType type = CommandType.Text, Action<IDataReader, T>? customReader = null, bool recompile = true, int timeOut = DefaultTimeOut, params object?[] ps)
        {
            using (var reader = SelectReader(sql, conn, trans, type, recompile, timeOut, ps))
            {
                //此处需要使用迭代器返回，DataReaderToObject内部是迭代器，如直接返回DataReaderToObject的迭代器，那么reader会提前dispose导致异常发生
                foreach (var item in DataReaderTo(reader, customReader))
                    yield return item;
            }
        }
        public static async ValueTask<IEnumerable<T>> SelectCustomReaderAsync<T>(string sql, IDbConnection conn, IDbTransaction? trans, CommandType type = CommandType.Text, Action<IDataReader, T>? customReader = null, bool recompile = true, int timeOut = DefaultTimeOut, params object?[] ps)
        {
            return await SelectCustomReaderAsync(CancellationToken.None, sql, conn, trans, type, customReader, recompile, timeOut, ps);
        }
        public static async ValueTask<IEnumerable<T>> SelectCustomReaderAsync<T>(CancellationToken cancellationToken, string sql, IDbConnection conn, IDbTransaction? trans, CommandType type = CommandType.Text, Action<IDataReader, T>? customReader = null, bool recompile = true, int timeOut = DefaultTimeOut, params object?[] ps)
        {
            using (var reader = await SelectReaderAsync(cancellationToken, sql, conn, trans, type, recompile, timeOut, ps))
            {
                //此处需要使用迭代器返回，DataReaderToObject内部是迭代器，如直接返回DataReaderToObject的迭代器，那么reader会提前dispose导致异常发生，但异步方法没办法使用迭代器返回，只能先把迭代结果保存到数组后直接返回
                return await DataReaderToAsync(cancellationToken, reader, customReader);
            }
        }
    }
}
