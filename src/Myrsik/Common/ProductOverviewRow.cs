using Myrsik.Data.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace Myrsik.Common
{
    public class ProductOverviewRow
    {
        public string ProductUrl { get; set; }
        public string ProductImage { get; set; }
        public string Category { get; set; }
        public string ProductName { get; set; }
        public int Count { get; set; }
    }
}
