using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EosCore.Common.Data.SqlBuilder
{
    public struct SqlBuilderParameter
    {
        /// <summary>
        /// 表示当Value为null时构造的参数值使用null而不是使用DbNull
        /// 在传入Sql语句时，null值会构造成参数值DEFAULT（Sql关键字），表示没有这个参数。
        /// 参数值使用DEFAULT时，当参数为存储过程、函数的参数则使用存储过程、函数定义中的默认值
        /// </summary>
        public bool IsNull { get; set; }
        /// <summary>
        /// 参数名
        /// </summary>
        public string ParameterName { get; set; }
        /// <summary>
        /// 值
        /// </summary>
        public object? Value { get; set; }
        public object? GetDbValue()
        {
            if (Value == null && IsNull)
                return null;
            return DbHelper.GetDbValue(Value);
        }
        public IDbDataParameter? ToParameter(IDbProviderFactory provider)
        {
            var param = provider.CreateParameter();
            if (param != null)
            {
                param.ParameterName = ParameterName;
                param.Value = GetDbValue();
            }
            return param;
        }
        public IDbDataParameter ToParameter(IDbCommand command)
        {
            var param = command.CreateParameter();
            param.ParameterName = ParameterName;
            param.Value = GetDbValue();
            return param;
        }
        public SqlBuilderParameter(string parameterName, object? value, bool isNull)
        {
            ParameterName = parameterName;
            Value = value;
            IsNull = isNull;
        }
    }
}
