using Myrsik.Data.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace Myrsik.Common
{
    public class ProductPriceRow
    {
        public string Category { get; set; }
        public string ProductName { get; set; }
        public int Count { get; set; }

        public Dictionary<string, string> Prices { get; set; }
    }
}
