using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

using X.PagedList;

using Myrsik.Data.Interfaces;
using Myrsik.Data.Models;

namespace Myrsik.ViewModels
{
    public class CatalogViewModel: ICategoriesViewModel
    {
        public List<Category> Categories { get; set; }
        public List<ProductOverviewViewModel> Products { get; set; }

        public List<ProductOverviewViewModel> RecomendedProducts { get; set; }

        public Guid SelectedCategory { get; set; }
        public String CategoryDescription { get; set; }
        public String CategoryName { get; set; }
    }
}
