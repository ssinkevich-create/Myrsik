using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Hosting;

using Myrsik.Data.Interfaces;
using Myrsik.Data.Common;
using Myrsik.ViewModels;
using Myrsik.Data.Models;
using AutoMapper;
using Myrsik.Extensions;
using Myrsik.Services;
using Myrsik.Common;


namespace Myrsik.Controllers
{
    [Authorize(Roles = "Admin")]
    public class ReportsController : Controller
    {
        private readonly IOrderRequestRepository _orderRequestRepository;
        private readonly IProductRepository _productRepository;
        private readonly IOrderRepository _orderRepository;
        private readonly ICategoryRepository _categoryRepository;
        private readonly ICustomerRepository _customerRepository;
        private readonly ILogService _logService;
        private readonly IHostingEnvironment _hostingEnvironment;

        public const string WordContentType = "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet.main+xml";

        public const int StartYear = 2019;

        public ReportsController(IOrderRequestRepository orderRequestRepository, IProductRepository productRepository, 
            IOrderRepository orderRepository, ICategoryRepository categoryRepository,
            ILogService logService,
            ICustomerRepository customerRepository, IHostingEnvironment hostingEnvironment)
        {
            _orderRequestRepository = orderRequestRepository;
            _productRepository = productRepository;
            _orderRepository = orderRepository;
            _categoryRepository = categoryRepository;
            _logService = logService;
            _customerRepository = customerRepository;
            _hostingEnvironment = hostingEnvironment;
        }

        [HttpGet]
        public IActionResult CurrentMonth()
        {
            var now = DateTime.Now.Date;
            var from = new DateTime(now.Year, now.Month, 1);
            var to = now.AddDays(1).AddSeconds(-1);
            var resultBytes = ExcelService.FillDocument(GetData(from, to));

            return File(resultBytes, WordContentType, "report_" + from.ToString("yyyy_MM") + ".xlsx");
        }

        [HttpGet]
        public IActionResult PrevMonth()
        {
            var now = DateTime.Now.Date;
            var from = new DateTime(now.Year, now.Month, 1).AddMonths(-1);
            var to = new DateTime(now.Year, now.Month, 1);
            var resultBytes = ExcelService.FillDocument(GetData(from, to));

            return File(resultBytes, WordContentType, "report_" + from.ToString("yyyy_MM") + ".xlsx");
        }

        [HttpGet]
        public IActionResult Full()
        {
            var from = DateTime.Now.Date.AddYears(-2);
            var to = DateTime.Now.Date.AddDays(1).AddSeconds(-1);
            var resultBytes = ExcelService.FillDocument(GetData(from, to));

            return File(resultBytes, WordContentType, "report_full.xlsx");
        }

        [HttpGet]
        public IActionResult Product()
        {
            var resultBytes = ExcelService.FillDocument(GetProductData().ToList());

            return File(resultBytes, WordContentType, "report_product.xlsx");
        }

        [HttpGet]
        public IActionResult ProductList()
        {
            var resultBytes = ExcelService.FillDocument(GetProductOverviewData().ToList());

            return File(resultBytes, WordContentType, "overview_product.xlsx");
        }


        [HttpGet]
        public IActionResult Prices()
        {
            var resultBytes = ExcelService.FillDocument(GetProductOverviewPrices().ToList());

            return File(resultBytes, WordContentType, "Product_prices.xlsx");
        }

        public IEnumerable<ProductReportRow> GetProductData()
        {
            int totalCount;
            int filteredCount;
            var filter = new RequestFilter() { PageSize = 100, Page = 1, SortBy = "Name", SortDir = "asc" };
            var categories = _categoryRepository.GetPagedList(filter, out filteredCount, out totalCount, p => p.Products).ToList();

            foreach (var category in categories)
            {
                foreach (var product in category.Products.OrderBy(x => x.SeoUrl))
                {
                    var periods = _orderRepository.OrderDetailsForProduct(product.Id).SelectMany(x => x.Intervals).ToList();
                    var period = GroupPeriods(periods);
                    var sum = periods.Sum(x => x.Price);
                    yield return new ProductReportRow()
                    {
                        Category = category.Name,
                        ProductId = product.Id.ToString(),
                        ProductName = product.Name,
                        ProductUrl = Request.Scheme + "://" + Request.Host + Url.RouteUrl("product", new { categoryName = category.SeoUrl, productName = product.SeoUrl }),
                        Interval = period,
                        Sum = sum
                    };
                }
            }
        }

        public IEnumerable<ProductOverviewRow> GetProductOverviewData()
        {
            int totalCount;
            int filteredCount;
            var filter = new RequestFilter() { PageSize = 100, Page = 1, SortBy = "Name", SortDir = "asc" };
            var categories = _categoryRepository.GetPagedList(filter, out filteredCount, out totalCount, p => p.Products).ToList();

            foreach (var category in categories)
            {
                foreach (var group in category.Products.Where(pr => !pr.IsDeleted).OrderBy(pr => pr.Name).GroupBy(x => !String.IsNullOrEmpty(x.ProductGroup) ? x.ProductGroup : Guid.NewGuid().ToString()))
                {
                    var product = group.First();
                    var file = _productRepository.FindById(product.Id, prop => prop.Files).Files.OrderBy(f => f.Order).FirstOrDefault();
                    yield return new ProductOverviewRow()
                    {
                        Category = category.Name,
                        ProductName = product.Name,
                        ProductUrl = Request.Scheme + "://" + Request.Host + Url.RouteUrl("product", new { categoryName = category.SeoUrl, productName = product.SeoUrl }),
                        ProductImage = file == null ? "": file.PreviewPath,
                        Count = group.Count()
                    };
                }
            }
        }

        public IEnumerable<ProductPriceRow> GetProductOverviewPrices()
        {
            int totalCount;
            int filteredCount;
            var filter = new RequestFilter() { PageSize = 100, Page = 1, SortBy = "Name", SortDir = "asc" };
            var categories = _categoryRepository.GetPagedList(filter, out filteredCount, out totalCount, p => p.Products).ToList();

            foreach (var category in categories)
            {
                foreach (var group in category.Products.Where(pr => !pr.IsDeleted).OrderBy(pr => pr.Name).GroupBy(x => !String.IsNullOrEmpty(x.ProductGroup) ? x.ProductGroup : Guid.NewGuid().ToString()))
                {
                    var product = group.First();
                    var file = _productRepository.FindById(product.Id, prop => prop.Prices);
                    yield return new ProductPriceRow()
                    {
                        Category = category.Name,
                        ProductName = product.Name,
                        Prices = file.Prices.ToDictionary(x => String.Format("{0} {1}", x.Period, x.PeriodType), y => y.Price.ToString()),
                        Count = group.Count()
                    };
                }
            }
        }

        public String GroupPeriods(List<PeriodPrice> intervals)
        {
            var groups = intervals.GroupBy(x => x.PeriodType);
            return String.Join("; ", groups.Select(x => String.Format("{0} {1}", x.Sum(pr => pr.Period), x.First().PeriodType.ToString())));
        }

        public List<OrderReportRow> GetData(DateTime from, DateTime to)
        {
            var newOrders = _orderRepository.GetAll().Where(x => x.CreatedDate >= from && x.CreatedDate <= to).ToList().
                SelectMany(order => order.Items.Select(item => new OrderReportRow() {
                    CreatedDate = order.CreatedDate, Type = "Новый", ProductName = item.Product.Name, Period =  item.Intervals.First().Title, Sum = item.Intervals.First().Price
                })).ToList();
            

            var continuedOrders = _orderRepository.GetAll().SelectMany(x => x.Items.Where(item => item.Intervals.Count > 1))
                .SelectMany(item => item.Intervals.OrderBy(interval => interval.CreatedDate).Skip(1).Where(x => x.CreatedDate >= from && x.CreatedDate <= to)
                .Select(period => new OrderReportRow()
                {
                    CreatedDate = period.CreatedDate,
                    Type = "Продление",
                    ProductName = item.Product.Name,
                    Period = period.Title,
                    Sum = period.Price
                })).ToList();

            var res = new List<OrderReportRow>();
            res.AddRange(newOrders);
            res.AddRange(continuedOrders);
            return res.OrderBy(x => x.CreatedDate).ToList();
        }
    }
}
