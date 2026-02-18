using Myrsik.ViewModels;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace Myrsik.Extensions
{
    public static class FilterExtensions
    {
        public static String[] ToQueryString(this IList<FilterOption> list)
        {
            return list.Where(x => x.Selected).Select(x => x.Name).ToArray();
        }
    }
}
