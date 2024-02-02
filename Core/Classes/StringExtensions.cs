using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Core.Classes
{
    public static class StringExtensions
    {
        public static string ToCamelCase(this string str) { return str.ToCamelCase(); }
        public static string Truncate(this string str, int maxLength)
        {

            if (string.IsNullOrEmpty(str)) return str;

            return str.Length <= maxLength ? str : str.Substring(0, maxLength);
        }
    }
}
