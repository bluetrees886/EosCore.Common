using System;
using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EosCore.Common.Data
{
    public static partial class DbHelper
    {
        private static string _singleUnbrackets(string value, char initialBracket, char closingBracket)
        {
            if (!string.IsNullOrEmpty(value))
            {
                //return value.TrimStart('[').TrimEnd(']');
                return value.TrimStart(initialBracket).TrimEnd(closingBracket);
            }
            return value;
        }
        private static string _singleBbrackets(string value, char initialBracket, char closingBracket)
        {
            if (!string.IsNullOrEmpty(value) && (!value.StartsWith(initialBracket) || !value.EndsWith(closingBracket)))
            {
                return $"{initialBracket}{value}{closingBracket}";
            }
            return value;
        }

        [return: NotNullIfNotNull(nameof(value))]
        public static string? Brackets(string? value, string? suffix = null, char initialBracket = '"', char closingBracket = '"')
        {
            if (!string.IsNullOrEmpty(value))
            {
                var ret = string.Join(".", value.Split('.').Select(v => _singleBbrackets(v, initialBracket, closingBracket)));
                return $"{ret.Substring(0, ret.Length - 1)}{suffix}{closingBracket}";
            }
            return value;
        }
        [return: NotNullIfNotNull(nameof(value))]
        public static string? Unbrackets(string? value, char initialBracket = '"', char closingBracket = '"')
        {
            if (!string.IsNullOrEmpty(value))
            {
                return string.Join(".", value.Split('.').Select(v => _singleUnbrackets(v, initialBracket, closingBracket)));
            }
            return value;
        }
        public static IEnumerable<string> UnbracketsToList(string? value, char initialBracket = '"', char closingBracket = '"')
        {
            if (!string.IsNullOrEmpty(value))
            {
                return value.Split('.').Select(v => _singleUnbrackets(v, initialBracket, closingBracket));
            }
            return Enumerable.Empty<string>();
        }
    }
}
