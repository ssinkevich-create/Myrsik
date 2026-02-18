using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

using X.PagedList;

using Myrsik.Data.Interfaces;
using Myrsik.Data.Models;

namespace Myrsik.ViewModels
{
    public class ProductDetailsViewModel : ICategoriesViewModel
    {
        public List<Category> Categories { get; set; }
        public ProductViewModel Product { get; set; }

        public Guid SelectedCategory { get; set; }
        public String CategoryName { get; set; }
    }
}
