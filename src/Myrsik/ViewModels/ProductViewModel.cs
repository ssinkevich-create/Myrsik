using Myrsik.Data.Models;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Threading.Tasks;

namespace Myrsik.ViewModels
{
    public class ProductViewModel: BaseViewModel
    {
        public ProductViewModel()
        {
            Prices = new List<PeriodPrice> {
                new PeriodPrice() { Period = 1 },
                new PeriodPrice() { Period = 2 },
                new PeriodPrice() { Period = 3 },
                new PeriodPrice() { Period = 4 },
            };

            Files = new List<FileViewModel> {
                new FileViewModel() { Order = 1 },
                new FileViewModel() { Order = 2 },
                new FileViewModel() { Order = 3 },
                new FileViewModel() { Order = 4 },
                new FileViewModel() { Order = 5 },
                new FileViewModel() { Order = 6 }
            };
        }

        [Required]
        [StringLength(100)]
        public String Name { get; set; }

        [Required]
        public String Description { get; set; }

        [Required]
        [StringLength(50)]
        public String Manufacturer { get; set; }

        [RegularExpression(@"^[a-zA-Z-\d]{1,100}$", ErrorMessage = @"Seo url может содержать только латинские буквы, цифры и символ ""-""")]
        [StringLength(100)]
        public String SeoUrl { get; set; }

        [StringLength(100)]
        public String SeoCanonicalUrl { get; set; }

        [StringLength(100)]
        public String ProductGroup { get; set; }

        public String Info { get; set; }

        public Double GuaranteePrice { get; set; }

        public ProductStatus Status { get; set; } = ProductStatus.Other;

        public Guid CategoryId { get; set; }

        public CategoryViewModel Category { get; set; }

        public String Title
        {
            get
            {
                return String.Format("{0} {1} {2}", Category != null ? Category.Name : "", Manufacturer, Name);
            }
        }

        [StringLength(250)]
        public String VideoUri { get; set; }

        [StringLength(1250)]
        public String Bundle { get; set; }

        public List<PeriodPrice> Prices { get; set; }
        public List<FileViewModel> Files { get; set; }

        public bool Available { get { return Status == ProductStatus.Available; } }
    }
}
