using System;
using System.Collections;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Data.Common;
using System.Diagnostics.CodeAnalysis;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EosCore.Common.Data.SqlBuilder
{
    public class SqlBuilderContext : ISqlBuilderContext
    {
        private Action<string> _notSupportAction;
        private void _notSupportException(string message)
        {
            throw new NotSupportedException(message);
        }
        private void _notSupportIgnore(string message)
        {

        }
        private List<Func<SqlBuilderParameter>> _sharedParameters = new List<Func<SqlBuilderParameter>>();
        private static bool _any(IEnumerable objects)
        {
            foreach (var obj in objects)
            {
                return true;
            }
            return false;
        }
        private class InnerSqlBuilderContext
        {
            private List<SqlBuilderParameter> _parameters = new List<SqlBuilderParameter>();
            private StringBuilder _sql = new StringBuilder();
            public bool IsEmpty { get => Length == 0; }
            protected virtual SqlBuilderParameter doCreateParameter(object? value, bool isNull)
            {
                var parameter = new SqlBuilderParameter($"@para{_parameters.Count}", value, isNull);
                _parameters.Add(parameter);
                return parameter;
            }
            public virtual int Length
            {
                get
                {
                    return _sql.Length;
                }
            }
            public virtual SqlBuilderParameter CreateNullValueParameter()
            {
                return doCreateParameter(null, true);
            }
            public virtual SqlBuilderParameter CreateParameter()
            {
                return doCreateParameter(null, false);
            }
            public virtual IEnumerable<SqlBuilderParameter> CreateParameter(object? value)
            {
                if (value != null && !(value is string) && value is IEnumerable ve)
                {
                    var type = value.GetType();
                    if (!type.IsValueType &&
                        Nullable.GetUnderlyingType(type) == null)
                    {
                        foreach (var p in CreateParameters(ve))
                            yield return p;
                    }
                    else
                        yield return doCreateParameter(value, false);
                }
                else
                    yield return doCreateParameter(value, false);
            }
            public virtual IEnumerable<SqlBuilderParameter> CreateParameters(IEnumerable value)
            {
                foreach (var pv in value)
                    yield return doCreateParameter(pv, false);
            }
            public virtual void AddParameter(SqlBuilderParameter parameter)
            {
                _parameters.Add(parameter);
            }
            public int Index
            {
                get;
                private set;
            }
            public void Append(string? value)
            {
                _sql.Append(value);
            }
            public void Next(string end = "")
            {
                Index = Index + 1;
                _sql.AppendLine(end);
            }
            public void Reset(IEnumerable<Func<SqlBuilderParameter>> shareParameters)
            {
                _sql.Clear();
                _parameters.Clear();
                foreach (var spara in shareParameters)
                    _parameters.Add(spara());
                Index = 0;
            }
            public string GetSql()
            {
                return _sql.ToString();
            }
            public IDbDataParameter[] GetParameters(IDbCommand command)
            {
                return _parameters.Select(p => p.ToParameter(command)).ToArray();
            }
            public IDbDataParameter?[] GetParameters(IDbProviderFactory factory)
            {
                return _parameters.Select(p => p.ToParameter(factory)).ToArray();
            }
            public InnerSqlBuilderContext(IEnumerable<Func<SqlBuilderParameter>> shareParameters)
            {
                foreach (var spara in shareParameters)
                    _parameters.Add(spara());
            }
        }
        private List<InnerSqlBuilderContext> _innerContexts;
        [AllowNull]
        private InnerSqlBuilderContext _currentContext;
        private int _nextContextIndex;
        private void _ini()
        {
            Index = 0;
            _nextContextIndex = 0;
            _newContext();
        }
        private void _newContext()
        {
            if (_nextContextIndex >= _innerContexts.Count)
            {
                _currentContext = new InnerSqlBuilderContext(_sharedParameters);
                _innerContexts.Add(_currentContext);
            }
            else
            {
                _currentContext = _innerContexts[_nextContextIndex];
                _currentContext.Reset(_sharedParameters);
            }
            _nextContextIndex++;
        }
        private NameManage _sourceNames = new NameManage("S");
        private NameManage _targetNames = new NameManage("T");
        private int _maxLines;
        private IEnumerable<ISqlCommand> _doGetValidSql(IDbCommand command)
        {
            for (var i = 0; i < _nextContextIndex; i++)
            {
                var context = _innerContexts[i];
                var sql = context.GetSql();
                if (!string.IsNullOrEmpty(sql))
                {
                    var parameter = context.GetParameters(command);
                    yield return new SqlCommand(sql, parameter);
                }
            }
        }
        private IEnumerable<ISqlCommand> _doGetValidSql(IDbProviderFactory factory)
        {
            for (var i = 0; i < _nextContextIndex; i++)
            {
                var context = _innerContexts[i];
                var sql = context.GetSql();
                if (!string.IsNullOrEmpty(sql))
                {
                    var parameter = context.GetParameters(factory);
                    yield return new SqlCommand(sql, parameter);
                }
            }
        }
        private IEnumerable<string> _doGetSql()
        {
            for (var i = 0; i < _nextContextIndex; i++)
            {
                var context = _innerContexts[i];
                var sql = context.GetSql();
                if (!string.IsNullOrEmpty(sql))
                {
                    yield return sql;
                }
            }
        }

        public SqlBuilderContext(bool ignoreNotSupport = false) : this(128, ignoreNotSupport)
        {
        }
        public SqlBuilderContext(int maxLines, bool ignoreNotSupport = false)
        {
            _notSupportAction = ignoreNotSupport ? _notSupportIgnore : _notSupportException;
            _maxLines = maxLines;
            _innerContexts = new List<InnerSqlBuilderContext>();
            _ini();
        }
        public bool IsNotEmpty { get => _innerContexts.Take(_nextContextIndex).Any(c => !c.IsEmpty); }
        public virtual int Length
        {
            get
            {
                return _innerContexts.Take(_nextContextIndex).Sum(c => c.Length);
            }
        }
        /// <summary>
        /// 创建值为null的参数，即IsNull为true
        /// </summary>
        /// <returns></returns>
        public virtual SqlBuilderParameter CreateNullValueParameter()
        {
            return _currentContext.CreateNullValueParameter();
        }
        /// <summary>
        /// 创建null参数，值为DbNull，即IsNull为false
        /// </summary>
        /// <returns></returns>
        public virtual SqlBuilderParameter CreateParameter()
        {
            return _currentContext.CreateParameter();
        }
        /// <summary>
        /// 创建参数
        /// </summary>
        /// <param name="value">参数值</param>
        /// <returns></returns>
        public virtual IEnumerable<SqlBuilderParameter> CreateParameter(object? value)
        {
            return _currentContext.CreateParameter(value);
        }
        public virtual IEnumerable<SqlBuilderParameter> CreateParameters(IEnumerable value)
        {
            return _currentContext.CreateParameters(value);
        }
        public virtual void AddShareParameter(Func<SqlBuilderParameter> parameter)
        {
            _currentContext.AddParameter(parameter());
            _sharedParameters.Add(parameter);
        }
        public int Index
        {
            get;
            private set;
        }
        public void Append(string? value)
        {
            _currentContext.Append(value);
        }
        /// <summary>
        /// 完整一条语句结束
        /// </summary>
        /// <param name="end">附带的结束语句</param>
        /// <returns>返回值为false表示未开启新上下文，true表示开启了新上下文，用于控制语句数量，当语句过多时时Sql太长无法执行</returns>
        public bool Next(string end = "")
        {
            Index = Index + 1;
            _currentContext.Next(end);
            if (_currentContext.Index >= _maxLines)
            {
                _newContext();
                return true;
            }
            return false;
        }
        public void Reset()
        {
            _ini();
            _sourceNames.Reset();
            _targetNames.Reset();
        }
        public IEnumerable<ISqlCommand> GetSqlList(IDbProviderFactory factory)
        {
            return _doGetValidSql(factory).ToArray();
        }
        public IEnumerable<ISqlCommand> GetSqlList(IDbConnection conn)
        {
            using (var command = conn.CreateCommand())
            {
                return _doGetValidSql(command).ToArray();
            }
        }
        public string GetSql()
        {
            return string.Join(";", _doGetSql());
        }
        public string CurrentSourceName
        {
            get
            {
                return _sourceNames.Current;
            }
        }
        public string PushSourceName()
        {
            return _sourceNames.Push();
        }
        public string PushSourceName(string name)
        {
            return _sourceNames.Push(name);
        }
        public string PopSourceName()
        {
            return _sourceNames.Pop();
        }
        public string CurrentTargetName
        {
            get
            {
                return _targetNames.Current;
            }
        }
        public string PrevSourceName
        {
            get
            {
                return _sourceNames.Prev;
            }
        }

        public string PrevTargetName
        {
            get
            {
                return _targetNames.Prev;
            }
        }
        public string PushTargetName()
        {
            return _targetNames.Push();
        }
        public string PushTargetName(string name)
        {
            return _targetNames.Push(name);
        }
        public string PopTargetName()
        {
            return _targetNames.Pop();
        }

        public void NotSupported(string message)
        {
            _notSupportAction(message);
        }

        public string GetSourceOffsetName(int offset)
        {
            return _sourceNames.GetOffsetName(offset);
        }

        public string GetTargeOffsetName(int offset)
        {
            return _targetNames.GetOffsetName(offset);
        }
    }
    class TextDbProviderFactory : IDbProviderFactory
    {
        public static TextDbProviderFactory Instance { get; } = new TextDbProviderFactory();
        private TextDbProviderFactory()
        {

        }
        public string ProviderName => "System.Data.Text";

        public IDbCommand? CreateCommand()
        {
            return null;
        }

        public IDbConnection? CreateConnection()
        {
            return null;
        }

        public IDbDataAdapter? CreateDataAdapter()
        {
            return null;
        }

        public IDbDataParameter? CreateParameter()
        {
            return new TextDbParameter();
        }

        public string GetDataSource(IDbConnection conn)
        {
            if (conn is DbConnection dbConn)
                return dbConn.DataSource;
            return string.Empty;
        }

        public string GetServerVersion(IDbConnection conn)
        {
            if (conn is DbConnection dbConn)
                return dbConn.ServerVersion;
            return string.Empty;
        }
    }
    class TextDbParameter : DbParameter
    {
        public override string ToString()
        {
            return $"{SourceColumn}={(Value ?? "NULL")}";
        }
        public TextDbParameter() : this(string.Empty, null)
        {

        }
        public TextDbParameter(string name, object? value) : base()
        {
            if (value == null)
                ParameterName = $"(NULL)";
            else
                ParameterName = $"('{value}')";
            Value = value;
            SourceColumn = name;
        }
        public override DbType DbType { get; set; }
        public override ParameterDirection Direction { get; set; }
        public override bool IsNullable { get; set; }
        [DefaultValue("")]
        [AllowNull]
        public override string ParameterName { get; set; }
        public override int Size { get; set; }
        [DefaultValue("")]
        [AllowNull]
        public override string SourceColumn { get; set; }
        public override bool SourceColumnNullMapping { get; set; }
        public override object? Value { get; set; }

        public override void ResetDbType()
        {
        }
    }
    class NameManage
    {
        public string Category
        {
            get;
            private set;
        }
        private int _namesCount = 0;
        private Stack<string> _nameStack = new Stack<string>();
        public string Prev
        {
            get;
            private set;
        }
        public string Current
        {
            get;
            private set;
        }
        public string GetOffsetName(int offset)
        {
            if (!string.IsNullOrEmpty(Current))
                return $"{Current}_{offset}";
            return Current;
        }
        public string Push()
        {
            string name = $"N{Category}{_namesCount++}";
            Push(name);
            return name;
        }
        public string Push(string name)
        {
            if (_nameStack.Count > 0)
                Prev = _nameStack.Peek();
            else
                Prev = string.Empty;

            _nameStack.Push(name);
            Current = name;
            return name;
        }
        public string Pop()
        {
            Prev = _nameStack.Peek();
            var name = _nameStack.Pop();
            if (_nameStack.Count > 0)
                Current = _nameStack.Peek();
            else
                Current = string.Empty;
            return name;
        }
        public void Reset()
        {
            _namesCount = 0;
            _nameStack.Clear();
        }
        public NameManage(string category)
        {
            Category = category;
            Current = string.Empty;
            Prev = string.Empty;
        }
    }
}
