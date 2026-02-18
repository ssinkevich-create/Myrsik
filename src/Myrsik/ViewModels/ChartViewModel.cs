using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace Myrsik.ViewModels
{
    public class ChartViewModel
    {
        public string[] AxisX { get; set; }

        public int[] NewOrdersData { get; set; }

        public int[] ContinuedOrdersData { get; set; }

        public int[] TotalOrdersData { get; set; }

        public int[] Years { get; set; } 

        public int SelectedYear { get; set; }

        public DailyOrderStatistics Yesterday { get; set; }
        public DailyOrderStatistics Today { get; set; }
    }

    public class DailyOrderStatistics
    {
        public int New { get; set; }
        public int Continue { get; set; }
        public int Total { get { return New + Continue; } }
    }
}
