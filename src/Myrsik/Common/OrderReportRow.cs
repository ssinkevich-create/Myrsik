using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace Myrsik.Common
{
    public class OrderReportRow
    {
        public string Type { get; set; }
        public DateTime CreatedDate { get; set; }
        public String ProductName { get; set; }
        public String Period { get; set; }
        public int Sum { get; set; }
    }
}
