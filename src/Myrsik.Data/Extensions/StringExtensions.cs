using System;
using System.Text.RegularExpressions;

namespace Myrsik.Data.Extensions
{
    public static class StringExtensions
    {
        public static bool Contains(this string source, string toCheck, StringComparison comp)
        {
            return source.IndexOf(toCheck, comp) >= 0;
        }

        public static String FormatPhoneNumber(this string source)
        {
            var regExp = new Regex(@"(\d{3})(\d{2})(\d{3})(\d{2})(\d{2})", RegexOptions.Compiled);
            return regExp.Replace(source, "+$1 $2 $3 $4 $5");
        }

        public static String TrimPhoneNumber(this string source)
        {
            if (source == null)
                return null;

            var regExp = new Regex(@"[+\s]", RegexOptions.Compiled);
            return regExp.Replace(source, "");
        }
    }
}
