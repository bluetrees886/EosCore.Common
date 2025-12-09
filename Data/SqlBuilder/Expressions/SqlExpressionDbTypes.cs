using System;
using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EosCore.Common.Data.SqlBuilder.Expressions
{
    public static class SqlExpressionDbTypes
    {
        public static string? GetSqlType(Type? type)
        {
            if (type == typeof(long) || type == typeof(ulong))
                return BigInt;
            if (type == typeof(int) || type == typeof(uint))
                return Int;
            if (type == typeof(short) || type == typeof(ushort))
                return SmallInt;
            if (type == typeof(byte) || type == typeof(sbyte))
                return TinyInt;
            if (type == typeof(float))
                return Float;
            if (type == typeof(double))
                return Double;
            if (type == typeof(decimal))
                return Decimal;
            if (type == typeof(DateTime))
                return DateTime;
            if (type == typeof(DateTimeOffset))
                return TimeStamp;
            if (type == typeof(bool))
                return Bit;
            if (type == typeof(string))
                return VarCharacter;
            return default;
        }
        public const string BigInt = "BIGINT";
        public const string Int = "INTEGER";
        public const string SmallInt = "SMALLINT";
        public const string TinyInt = "TINYINT";
        public const string Bit = "BIT";
        public const string Decimal = "DECIMAL";
        public const string Numeric = "NUMERIC";
        public const string Money = "MONEY";
        public const string SmallMoney = "SMALLMONEY";
        public const string Float = "FLOAT";
        public const string Real = "REAL";
        public const string Date = "DATE";
        public const string Time = "TIME";
        public const string DateTime2 = "DATETIME2";
        public const string DateTime = "DATETIME";
        public const string DateTimeOffset = "DATETIMEOFFSET";
        public const string SmallDateTime = "SMALLDATETIME";
        public const string Char = "CHAR";
        public const string VarChar = "VARCHAR";
        public const string Text = "Text";
        public const string NChar = "NCHAR";
        public const string NVarChar = "NVARCHAR";
        public const string NText = "NText";
        public const string Xml = "XML";
        public const string Double = "DOUBLE PRECISION";
        public const string TimeStamp = "TIMESTAMP";
        public const string VarCharacter = "CHARACTER VARYING";
        public const string Binary = "BINARY";
        public const string VarBinary = "BINARY VARYING";
    }
}
