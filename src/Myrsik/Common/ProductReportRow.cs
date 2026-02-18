using Myrsik.Data.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace Myrsik.Common
{
    public class ProductReportRow
    {
        public string ProductId { get; set; }
        public string ProductUrl { get; set; }
        public string Category { get; set; }
        public string ProductName { get; set; }
        public string Interval { get; set; }
        public int Sum { get; set; }
    }
}
