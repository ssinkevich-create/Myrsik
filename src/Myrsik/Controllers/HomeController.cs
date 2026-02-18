using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Authorization;
using Myrsik.Data.Interfaces;
using AutoMapper;
using Myrsik.ViewModels;
using Myrsik.Data.Common;
using X.PagedList;

using DocumentFormat.OpenXml.Packaging;
using DocumentFormat.OpenXml.Wordprocessing;
using Microsoft.AspNetCore.Hosting;
using Myrsik.Services;

namespace Myrsik.Controllers
{
    //[Authorize(Roles = "Admin,Manager")]
    public class HomeController : Controller
    {
        private readonly ICategoryRepository _categoryRepository;
        private readonly IProductRepository _productRepository;
        private readonly IMapper _mapper;

        public HomeController(IMapper mapper, ICategoryRepository categoryRepository, IProductRepository productRepository)
        {
            _mapper = mapper;
            _categoryRepository = categoryRepository;
            _productRepository = productRepository;
        }

        [HttpGet]
        public IActionResult Index()
        {
            var model = new CatalogViewModel();
            model.Categories = _categoryRepository.GetAll().Where(x => !x.IsDeleted).OrderBy(x => x.Name).ToList();

            model.Products = _productRepository.AllGroupedIncluding(12, prop => prop.Category, prop => prop.Files, prop => prop.Prices)
                .Select(x => new ProductOverviewViewModel()
            {
                Name = x.Name,
                Category = x.Category.Name,
                CategoryUrl = x.Category.SeoUrl,
                SeoUrl = x.SeoUrl,
                Manufacturer = x.Manufacturer,
                Status = x.GroupStatus,
                Id = x.Id,
                Prices = x.Prices,
                PreviewPath = (x.Files != null && x.Files.Count() > 0) ? x.Files.OrderBy(f => f.Order).First().PreviewPath : "~/images/no-image.png",
                MinPrice = x.Prices.OrderBy(p => (double)p.Price / (double)p.Period).First()
            }).OrderBy(x => x.Status).ToList();

            return View(model);
        }

        public IActionResult ViewCategory(string categoryName)
        {
            var model = new CatalogViewModel();
            var category = _categoryRepository.FindByUrl(categoryName);
            if (category == null)
            {
                return NotFound();
            }

            model.SelectedCategory = category.Id;
            model.CategoryDescription = category.Description ?? "";
            model.CategoryName = !String.IsNullOrEmpty(category.SeoHeader) ? category.SeoHeader: category.Name;
            model.Categories = _categoryRepository.GetAll().Where(x => !x.IsDeleted).OrderBy(x => x.Name).ToList();
            model.Products = _productRepository.AllGroupedIncluding(model.SelectedCategory, prop => prop.Category, prop => prop.Files, prop => prop.Prices)
                 .Select(x => new ProductOverviewViewModel()
                 {
                     Name = x.Name,
                     Category = x.Category.Name,
                     CategoryUrl = x.Category.SeoUrl,
                     SeoUrl = x.SeoUrl,
                     Manufacturer = x.Manufacturer,
                     Status = x.GroupStatus,
                     Id = x.Id,
                     Prices = x.Prices,
                     PreviewPath = (x.Files != null && x.Files.Count() > 0) ? x.Files.OrderBy(f => f.Order).First().PreviewPath : "~/images/no-image.png",
                     MinPrice = x.Prices.OrderBy(p => (double)p.Price / (double)p.Period).First()
                 }).OrderBy(x => x.Status).ThenByDescending(x => (double)x.MinPrice.Price / (double)x.MinPrice.Period).ToList();

            model.RecomendedProducts = !category.RecomendedCategoryId.HasValue ? new List<ProductOverviewViewModel>() :
                _productRepository.AllGroupedIncluding(category.RecomendedCategoryId.Value, prop => prop.Category, prop => prop.Files, prop => prop.Prices)
                 .Select(x => new ProductOverviewViewModel()
                 {
                     Name = x.Name,
                     Category = x.Category.Name,
                     CategoryUrl = x.Category.SeoUrl,
                     SeoUrl = x.SeoUrl,
                     Manufacturer = x.Manufacturer,
                     Status = x.GroupStatus,
                     Id = x.Id,
                     Prices = x.Prices,
                     PreviewPath = (x.Files != null && x.Files.Count() > 0) ? x.Files.OrderBy(f => f.Order).First().PreviewPath : "~/images/no-image.png",
                     MinPrice = x.Prices.OrderBy(p => (double)p.Price / (double)p.Period).First()
                 }).OrderBy(x => x.Status).ThenByDescending(x => (double)x.MinPrice.Price / (double)x.MinPrice.Period).ToList();

            return View(model);
        }

        [HttpGet]
        public IActionResult Rules()
        {
            var model = new CatalogViewModel();
            model.Categories = _categoryRepository.GetAll().Where(x => !x.IsDeleted).OrderBy(x => x.Name).ToList();

            return View(model);
        }

        [HttpGet]
        public IActionResult Delivery()
        {
            var model = new CatalogViewModel();
            model.Categories = _categoryRepository.GetAll().Where(x => !x.IsDeleted).OrderBy(x => x.Name).ToList();

            return View(model);
        }

        [HttpGet]
        public IActionResult Contacts()
        {
            var model = new CatalogViewModel();
            model.Categories = _categoryRepository.GetAll().Where(x => !x.IsDeleted).OrderBy(x => x.Name).ToList();

            return View(model);
        }

        [HttpGet]
        public IActionResult Privacy()
        {
            return View();
        }

        [HttpGet]
        public IActionResult Search(ProductsFilter filter)
        {
            var model = new SearchViewModel();
            model.Categories = _categoryRepository.GetAll().Where(x => !x.IsDeleted).OrderBy(x => x.Name).ToList();
            model.Query = filter.Query;

            model.FilterCategories = model.Categories
                .Select(x => new FilterOption() { Name = x.Name, Value = x.SeoUrl, Selected = filter.Category.Any(c => c.Equals(x.SeoUrl)) })
                .OrderBy(x => x.Name).ToList();

            model.FilterManufacturers = _productRepository.FindBy(x => !x.IsDeleted).Select(x => x.Manufacturer).Distinct(StringComparer.OrdinalIgnoreCase)
                .Select(x => new FilterOption() { Name = x, Value = x, Selected = filter.Manufacturer.Any(c => c.Equals(x)) })
                .OrderBy(x => x.Name).ToList();

            int count;
            var products = _productRepository.GetGroupedPagedList(filter, out count, prop => prop.Category, prop => prop.Files, prop => prop.Prices)
                .Select(x => new ProductOverviewViewModel() {
                    Name = x.Name,
                    Category = x.Category.Name,
                    CategoryUrl = x.Category.SeoUrl,
                    Manufacturer = x.Manufacturer,
                    Status = x.GroupStatus,
                    SeoUrl = x.SeoUrl,
                    Id = x.Id,
                    Prices = x.Prices,
                    PreviewPath = (x.Files != null && x.Files.Count() > 0) ? x.Files.OrderBy(f => f.Order).First().PreviewPath: "~/images/no-image.png",
                    MinPrice = x.Prices.OrderBy(p => (double)p.Price / (double)p.Period).First()
                }).ToList();

            //products = Enumerable.Range(0, 100).Select(x => new ProductOverviewViewModel() { Name = x.ToString() }).ToList();
            //count = 500;

            model.Products = new StaticPagedList<ProductOverviewViewModel>(products, filter.Page, filter.PageSize, count);

            return View(model);
        }

        public IActionResult ProductDetails(String categoryName, String productName)
        {
            var category = _categoryRepository.FindByUrl(categoryName);
            if (category == null)
            {
                return NotFound();
            }

            var model = _productRepository.FindByUrl(productName, prop => prop.Category, prop => prop.Prices, prop => prop.Files);
            if (model == null)
            {
                return NotFound();
            }

            var productViewModel = _mapper.Map<ProductViewModel>(model);
            productViewModel.Files = model.Files.Select(x => _mapper.Map<FileViewModel>(x)).OrderBy(x => x.Order).ToList();
            productViewModel.Prices = productViewModel.Prices.OrderBy(x => x.PeriodType).ThenBy(x => x.Period).ToList();
            productViewModel.Status = model.GroupStatus;

            var viewModel = new ProductDetailsViewModel();
            viewModel.Product = productViewModel;
            viewModel.SelectedCategory = category.Id;
            viewModel.CategoryName = category.Name;
            viewModel.Categories = _categoryRepository.GetAll().Where(x => !x.IsDeleted).OrderBy(x => x.Name).ToList();

            return View(viewModel);
        }

        public IActionResult Error()
        {
            return View();
        }

        public IActionResult Status()
        {
            return Json(new { status = "ok", timestamp = DateTime.Now.ToString() });
        }
    }
}
