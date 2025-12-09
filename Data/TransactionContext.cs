using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EosCore.Common.Data
{
    public class TransactionContext : MarshalByRefObject
    {
        public IDbTransaction? Transaction
        {
            get;
            private set;
        }
        public IDbDataAccessor? DataAccessor
        {
            get;
            private set;
        }
        private List<DataObject> _updates = new List<DataObject>();
        private List<DataObject> _inserts = new List<DataObject>();
        private List<DataObject> _removes = new List<DataObject>();
        private IDictionary<T, K> _toDictionary<T, K>(IEnumerable<KeyValuePair<T, K>> value)
            where T : notnull
        {
            var ret = value as IDictionary<T, K> ?? new Dictionary<T, K>();
            if (value != null)
            {
                foreach (var item in value)
                {
                    ret[item.Key] = item.Value;
                }
            }
            return ret;
        }

        public void RecordUpdate(string tableName, IEnumerable<KeyValuePair<string, object?>> value, bool keepNullValue = false)
        {
            if (keepNullValue || (value != null && value.Where(v => v.Value != null).Any()))
                _updates.Add(new DataObject() { TableName = tableName, Value = _toDictionary(value) });
        }
        public void RecordInsert(string tableName, IEnumerable<KeyValuePair<string, object?>> value, bool keepNullValue = false)
        {
            if (keepNullValue || (value != null && value.Where(v => v.Value != null).Any()))
                _inserts.Add(new DataObject() { TableName = tableName, Value = _toDictionary(value) });
        }
        public void RecordRemove(string tableName, IEnumerable<KeyValuePair<string, object?>> value, bool keepNullValue = false)
        {
            if (keepNullValue || (value != null && value.Where(v => v.Value != null).Any()))
                _removes.Add(new DataObject() { TableName = tableName, Value = _toDictionary(value) });
        }

        public IEnumerable<DataObject> Updates
        {
            get
            {
                return _updates;
            }
        }
        public IEnumerable<DataObject> Inserts
        {
            get
            {
                return _inserts;
            }
        }
        public IEnumerable<DataObject> Removes
        {
            get
            {
                return _removes;
            }
        }

        public void ClearUpdates()
        {
            _updates.Clear();
        }

        public void ClearInserts()
        {
            _inserts.Clear();
        }

        public void ClearRemoves()
        {
            _removes.Clear();
        }

        public void ClearAllChanges()
        {
            ClearUpdates();
            ClearInserts();
            ClearRemoves();
        }

        public bool Rollbacked
        {
            get;
            internal set;
        }
        public Exception? Exception
        {
            get;
            internal set;
        }
        public void Merge(TransactionContext context)
        {
            //必须使用公开成员，DataSession是可能跨越Appdomain的，而TransactionContext是需要合并变更的，所以需要处理
            _updates.AddRange(context.Updates);
            _inserts.AddRange(context.Inserts);
            _removes.AddRange(context.Removes);
        }

        public TransactionContext(IDbTransaction? transaction, IDbDataAccessor? dataAccessor)
        {
            Transaction = transaction;
            DataAccessor = dataAccessor;
        }
    }
}
