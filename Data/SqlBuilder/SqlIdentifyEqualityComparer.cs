using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EosCore.Common.Data.SqlBuilder
{
    public class SqlIdentifyEqualityComparer : IEqualityComparer<string>
    {
        private IEnumerable<char> _getChars(IEnumerable<char> value)
        {
            foreach (var c in value)
            {
                if (c != '"' && c != '[' && c != ']')
                    yield return char.ToLower(c);
            }
        }
        private bool _equals(IEnumerable<char> x, IEnumerable<char> y)
        {
            bool bx = true;
            bool by = true;
            using (var ex = x.GetEnumerator())
            {
                using (var ey = y.GetEnumerator())
                {
                    while (bx && by)
                    {
                        if (ex.Current != ey.Current)
                            return false;
                        bx = ex.MoveNext();
                        by = ey.MoveNext();
                    }
                    return bx == by;
                }
            }
        }
        private void _getNextChar(ReadOnlySpan<char> chars, ref int i, out char c)
        {
            while (i > 0)
            {
                i--;
                c = chars[i];
                if (c != '"' && c != '[' && c != ']')
                {
                    c = char.ToLower(c);
                    return;
                }
            }
            //i为0时也需要减一，表示当前是非法位置，已经到结尾了。
            i--;
            c = default;
            return;
        }
        public bool Equals(string? x, string? y)
        {
            if (string.Equals(x, y, StringComparison.OrdinalIgnoreCase))
                return true;
            if (!string.IsNullOrEmpty(x) && !string.IsNullOrEmpty(y))
            {
                ReadOnlySpan<char> sx = x.AsSpan();
                ReadOnlySpan<char> sy = y.AsSpan();
                int i = sx.Length;
                int j = sy.Length;
                char cx;
                char cy;
                while (true)
                {
                    //必须要同时向后查找，否则一个到结尾另一个未继续向后查找导致异常
                    _getNextChar(sx, ref i, out cx);
                    _getNextChar(sy, ref j, out cy);
                    if (i >= 0 && j >= 0)
                    {
                        if (cx != cy)
                            return false;
                    }
                    else
                    {
                        return i < 0 && j < 0;
                    }
                }
            }
            return false;
        }

        public int GetHashCode(string obj)
        {
            if (obj == null)
                return 0;
            return new string(_getChars(obj).ToArray()).GetHashCode();
        }
        public static readonly SqlIdentifyEqualityComparer Default = new SqlIdentifyEqualityComparer();
    }
}
