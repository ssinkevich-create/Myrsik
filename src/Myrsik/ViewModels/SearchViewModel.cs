using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

using X.PagedList;

using Myrsik.Data.Interfaces;
using Myrsik.Data.Models;

namespace Myrsik.ViewModels
{
    public class SearchViewModel: ICategoriesViewModel
    {
        public List<Category> Categories { get; set; }

        public List<FilterOption> FilterCategories { get; set; }

        public List<FilterOption> FilterManufacturers { get; set; }

        public String Query { get; set; }
        public String SortBy { get; set; }

        public StaticPagedList<ProductOverviewViewModel> Products { get; set; }

    }

    public class FilterOption
    {
        public String Name { get; set; }
        public String Value { get; set; }
        public bool Selected { get; set; }
    }
}
