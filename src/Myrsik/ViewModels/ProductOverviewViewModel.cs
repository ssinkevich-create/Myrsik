using Myrsik.Data.Models;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Threading.Tasks;

namespace Myrsik.ViewModels
{
    public class ProductOverviewViewModel : BaseViewModel
    {
        public ProductOverviewViewModel()
        {
            
        }

        
        public String Name { get; set; }
        
        public String Manufacturer { get; set; }

        public ProductStatus Status { get; set; }

        public String Category { get; set; }
        public String CategoryUrl { get; set; }

        public String Title
        {
            get
            {
                return String.Format("{0} {1}", Name, Manufacturer);
            }
        }

        public List<PeriodPrice> Prices { get; set; }
        public PeriodPrice MinPrice { get; set; }
        public String PreviewPath { get; set; }
        public String SeoUrl { get; set; }

        public bool Available { get { return Status == ProductStatus.Available; } }
    }
}
