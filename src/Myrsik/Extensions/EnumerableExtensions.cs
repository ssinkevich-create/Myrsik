using Microsoft.AspNetCore.Mvc.Rendering;
using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace Myrsik.Extensions
{
    public static class EnumerableExtensions
    {
        public static SelectList ToSelectList<T>(this IEnumerable<T> list, string value = "Id", string text = "Name", object selectedValue = null)
        {
            return new SelectList(list, value, text, selectedValue);
        }

        public static MultiSelectList ToMultiSelectList<T>(this IEnumerable<T> list, string value = "Id", string text = "Name", IEnumerable selectedValues = null)
        {
            return new MultiSelectList(list, value, text, selectedValues);
        }
    }
}
