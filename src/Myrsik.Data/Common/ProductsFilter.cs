using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace Myrsik.Data.Common
{
    public class ProductsFilter
    {
        public String[] Manufacturer { get; set; } = new String[] { };
        public String[] Category{ get; set; } = new String[] { };
        public String Query { get; set; } = String.Empty;
        public String SortBy { get; set; } = String.Empty;
        public int PageSize { get; } = 30;
        public int Page { get; set; } = 1;
    }
}
