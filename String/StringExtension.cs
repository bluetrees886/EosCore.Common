using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EosCore.Common.String
{
    public static class StringExtension
    {
        private static Encoding _utf8 = new UTF8Encoding(false);
        private static char[] _hexCharsLower = new char[] {
            '0',
            '1',
            '2',
            '3',
            '4',
            '5',
            '6',
            '7',
            '8',
            '9',
            'a',
            'b',
            'c',
            'd',
            'e',
            'f'
        };
        private static char[] _hexCharsUpper = new char[] {
            '0',
            '1',
            '2',
            '3',
            '4',
            '5',
            '6',
            '7',
            '8',
            '9',
            'A',
            'B',
            'C',
            'D',
            'E',
            'F'
        };
        public static string ToHexLower(this byte[] buf)
        {
            char[] str = new char[buf.Length * 2];
            for (var i = 0; i < buf.Length; i++)
            {
                //低字节高字符位，高字节低字符位
                str[i * 2] = _hexCharsLower[(buf[i]) >> 4];
                str[i * 2 + 1] = _hexCharsLower[(buf[i] & 0x0F)];
            }
            return new string(str);
        }
        public static string ToHexUpper(this byte[] buf)
        {
            char[] str = new char[buf.Length * 2];
            for (var i = 0; i < buf.Length; i++)
            {
                //低字节高字符位，高字节低字符位
                str[i * 2] = _hexCharsUpper[(buf[i]) >> 4];
                str[i * 2 + 1] = _hexCharsUpper[(buf[i] & 0x0F)];
            }
            return new string(str);
        }
        private static string _computHash(System.Security.Cryptography.HashAlgorithm processor, string value)
        {
            //return BitConverter.ToString(Encoding.UTF8.GetBytes(value));
            return _computHash(processor, _utf8.GetBytes(value));
            //return string.Join(string.Empty, processor.ComputeHash(Encoding.UTF8.GetBytes(value)).Select(t => string.Format("{0:x2}", t)));
        }
        private static string _computHash(System.Security.Cryptography.HashAlgorithm processor, byte[] value)
        {
            return processor.ComputeHash(value).ToHexLower();
        }
        private static string _computeHash(Func<System.Security.Cryptography.HashAlgorithm> hashCreate, string value)
        {
            if (value == null)
                return string.Empty;
            using (var hash = hashCreate())
            {
                return _computHash(hash, value);
            }
        }
        private static string _computeHash(Func<System.Security.Cryptography.HashAlgorithm> hashCreate, byte[] value)
        {
            if (value == null)
                return string.Empty;
            using (var hash = hashCreate())
            {
                return _computHash(hash, value);
            }
        }
        
        public static string SHA1(this string value)
        {
            return _computeHash(System.Security.Cryptography.SHA1.Create, value);
        }

        public static string SHA256(this string value)
        {
            return _computeHash(System.Security.Cryptography.SHA256.Create, value);
        }

        public static string SHA512(this string value)
        {
            return _computeHash(System.Security.Cryptography.SHA512.Create, value);
        }

        public static string SHA384(this string value)
        {
            return _computeHash(System.Security.Cryptography.SHA384.Create, value);
        }

        public static string MD5(this string value)
        {
            return _computeHash(System.Security.Cryptography.MD5.Create, value);
        }

        public static string SHA256(this byte[] value)
        {
            return _computeHash(System.Security.Cryptography.SHA256.Create, value);
        }

        public static string SHA1(this byte[] value)
        {
            return _computeHash(System.Security.Cryptography.SHA1.Create, value);
        }

        public static string SHA512(this byte[] value)
        {
            return _computeHash(System.Security.Cryptography.SHA512.Create, value);
        }

        public static string SHA384(this byte[] value)
        {
            return _computeHash(System.Security.Cryptography.SHA384.Create, value);
        }

        public static string MD5(this byte[] value)
        {
            return _computeHash(System.Security.Cryptography.MD5.Create, value);
        }
        public static string XXHash64(this byte[] value)
        {
            //if (value == null)
            //    return string.Empty;
            //return BitConverter.GetBytes(XXHash64.xxHash.CalculateHash(value)).ToHexLower();
            return _computeHash(XXHash3.Create, value);
        }
        public static string XXHash64(this string value)
        {
            //if (value == null)
            //    return string.Empty;
            //return BitConverter.GetBytes(xxHashSharp.xxHash.CalculateHash(Encoding.Unicode.GetBytes(value))).ToHexLower();
            return _computeHash(XXHash3.Create, value);
        }
        public static string CRC32(this byte[] value)
        {
            if (value == null)
                return string.Empty;
            return BitConverter.GetBytes(Crc.GetCRC32(value)).ToHexLower();
        }
        public static string CRC32(this string? value)
        {
            if (value == null)
                return string.Empty;
            return BitConverter.GetBytes(Crc.GetCRC32(_utf8.GetBytes(value))).ToHexLower();
        }
        public static string CRC16(this byte[] value)
        {
            if (value == null)
                return string.Empty;
            return BitConverter.GetBytes(Crc.GetCRC16(value)).ToHexLower();
        }
        public static string CRC16(this string? value)
        {
            if (value == null)
                return string.Empty;
            return BitConverter.GetBytes(Crc.GetCRC16(_utf8.GetBytes(value))).ToHexLower();
        }
        public static string ToHex(this string? value)
        {
            if (value == null)
                return string.Empty;
            return _utf8.GetBytes(value).ToHexLower();
        }

        public static long ToLong(this string? value)
        {
            long rst;
            if (long.TryParse(value, out rst))
                return rst;
            return (long)ToDouble(value); ;
        }
        public static long ToLong(this string? value, long defaultValue)
        {
            long rst;
            if (long.TryParse(value, out rst))
                return rst;
            return (long)ToDouble(value, defaultValue); ;
        }
        public static ulong ToULong(this string? value)
        {
            ulong rst;
            if (ulong.TryParse(value, out rst))
                return rst;
            return (ulong)Math.Max(0, ToDouble(value));
        }
        public static ulong ToULong(this string? value, ulong defaultValue)
        {
            ulong rst;
            if (ulong.TryParse(value, out rst))
                return rst;
            return (ulong)Math.Max(0, ToDouble(value, defaultValue));
        }

        public static bool ToBoolean(this string? value)
        {
            bool rst;
            if (bool.TryParse(value, out rst))
                return rst;
            return false;
        }
        public static bool ToBoolean(this string? value, bool defaultValue)
        {
            bool rst;
            if (bool.TryParse(value, out rst))
                return rst;
            return defaultValue;
        }
        public static bool? ToNBoolean(this string? value)
        {
            bool rst;
            if (bool.TryParse(value, out rst))
                return rst;
            return null;
        }

        public static byte ToByte(this string? value)
        {
            byte rst;
            if (byte.TryParse(value, out rst))
                return rst;
            return (byte)Math.Max(0, ToDouble(value));
        }
        public static byte ToByte(this string? value, byte defaultValue)
        {
            byte rst;
            if (byte.TryParse(value, out rst))
                return rst;
            return (byte)Math.Max(0, ToDouble(value, defaultValue));
        }
        public static sbyte ToSByte(this string? value)
        {
            sbyte rst;
            if (sbyte.TryParse(value, out rst))
                return rst;
            return (sbyte)ToDouble(value);
        }
        public static sbyte ToSByte(this string? value, sbyte defaultValue)
        {
            sbyte rst;
            if (sbyte.TryParse(value, out rst))
                return rst;
            return (sbyte)ToDouble(value, defaultValue);
        }

        public static int ToInt(this string? value)
        {
            int rst;
            if (int.TryParse(value, out rst))
                return rst;
            return (int)ToDouble(value);
        }
        public static int ToInt(this string? value, int defaultValue)
        {
            int rst;
            if (int.TryParse(value, out rst))
                return rst;
            return (int)ToDouble(value, defaultValue);
        }
        public static uint ToUInt(this string? value)
        {
            uint rst;
            if (uint.TryParse(value, out rst))
                return rst;
            return (uint)Math.Max(0, ToDouble(value));
        }
        public static uint ToUInt(this string? value, uint defaultValue)
        {
            uint rst;
            if (uint.TryParse(value, out rst))
                return rst;
            return (uint)Math.Max(0, ToDouble(value, defaultValue));
        }

        public static short ToShort(this string? value)
        {
            short rst;
            if (short.TryParse(value, out rst))
                return rst;
            return (short)ToDouble(value);
        }
        public static short ToShort(this string? value, short defaultValue)
        {
            short rst;
            if (short.TryParse(value, out rst))
                return rst;
            return (short)ToDouble(value, defaultValue);
        }
        public static ushort ToUShort(this string? value)
        {
            ushort rst;
            if (ushort.TryParse(value, out rst))
                return rst;
            return (ushort)Math.Max(0, ToDouble(value));
        }
        public static ushort ToUShort(this string? value, ushort defaultValue)
        {
            ushort rst;
            if (ushort.TryParse(value, out rst))
                return rst;
            return (ushort)Math.Max(0, ToDouble(value, defaultValue));
        }

        public static long? ToNLong(this string? value)
        {
            long rst;
            if (long.TryParse(value, out rst))
                return rst;
            return null;
        }
        public static ulong? ToNULong(this string? value)
        {
            ulong rst;
            if (ulong.TryParse(value, out rst))
                return rst;
            return null;
        }

        public static byte? ToNByte(this string? value)
        {
            byte rst;
            if (byte.TryParse(value, out rst))
                return rst;
            return null;
        }
        public static sbyte? ToNSByte(this string? value)
        {
            sbyte rst;
            if (sbyte.TryParse(value, out rst))
                return rst;
            return null;
        }

        public static int? ToNInt(this string? value)
        {
            int rst;
            if (int.TryParse(value, out rst))
                return rst;
            return null;
        }
        public static uint? ToNUInt(this string? value)
        {
            uint rst;
            if (uint.TryParse(value, out rst))
                return rst;
            return null;
        }

        public static short? ToNShort(this string? value)
        {
            short rst;
            if (short.TryParse(value, out rst))
                return rst;
            return null;
        }
        public static ushort? ToNUShort(this string? value)
        {
            ushort rst;
            if (ushort.TryParse(value, out rst))
                return rst;
            return null;
        }

        public static decimal ToDecimal(this string? s)
        {
            decimal rst;
            if (decimal.TryParse(s, out rst))
                return rst;
            return 0m;
        }
        public static decimal ToDecimal(this string? s, decimal defaultValue)
        {
            decimal rst;
            if (decimal.TryParse(s, out rst))
                return rst;
            return defaultValue;
        }
        public static decimal? ToNDecimal(this string? s)
        {
            decimal rst;
            if (decimal.TryParse(s, out rst))
                return rst;
            return null;
        }
        public static double ToDouble(this string? s)
        {
            double rst;
            if (double.TryParse(s, out rst))
                return rst;
            return 0;
        }
        public static double ToDouble(this string? s, double defaultValue)
        {
            double rst;
            if (double.TryParse(s, out rst))
                return rst;
            return defaultValue;
        }
        public static double? ToNDouble(this string? s)
        {
            double rst;
            if (double.TryParse(s, out rst))
                return rst;
            return null;
        }
        public static float ToFloat(this string? s)
        {
            float rst;
            if (float.TryParse(s, out rst))
                return rst;
            return 0;
        }
        public static float ToFloat(this string? s, float defaultValue)
        {
            float rst;
            if (float.TryParse(s, out rst))
                return rst;
            return 0;
        }
        public static float? ToNFloat(this string? s)
        {
            float rst;
            if (float.TryParse(s, out rst))
                return rst;
            return null;
        }
    }
}
