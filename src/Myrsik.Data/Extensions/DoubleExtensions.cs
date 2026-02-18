using System.Globalization;

namespace Myrsik.Extensions
{
    public static class DoubleExtensions
    {
        public static string ToStringFormat(this double price, string format= "C", string cultureFormat = "en-US")
        {
            return price.ToString(format, new CultureInfo(cultureFormat));
        }
    }
}
