using System;
using System.Collections.Generic;
using System.Text;

namespace Ribbons
{
    public static class StringExtensions
    {
        public static bool IsNullOrEmpty(this string str)
        {
            return string.IsNullOrEmpty(str);
        }

        public static bool IsNullOrWhiteSpace(this string str)
        {
            return string.IsNullOrWhiteSpace(str);
        }

        public static byte[] ASCIIBytes(this string str)
        {
            return Encoding.ASCII.GetBytes(str);
        }

        public static byte[] UTF8Bytes(this string str)
        {
            return Encoding.UTF8.GetBytes(str);
        }
    }
}
