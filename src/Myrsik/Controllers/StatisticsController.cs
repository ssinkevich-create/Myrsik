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


namespace Myrsik.Controllers
{
    [Authorize(Roles = "Admin")]
    public class StatisticsController : Controller
    {
        private readonly IOrderRequestRepository _orderRequestRepository;
        private readonly IProductRepository _productRepository;
        private readonly IOrderRepository _orderRepository;
        private readonly ICustomerRepository _customerRepository;
        private readonly ILogService _logService;
        private readonly IHostingEnvironment _hostingEnvironment;

        public const int StartYear = 2019;

        public StatisticsController(IOrderRequestRepository orderRequestRepository, IProductRepository productRepository, IOrderRepository orderRepository, ILogService logService,
            ICustomerRepository customerRepository, IHostingEnvironment hostingEnvironment)
        {
            _orderRequestRepository = orderRequestRepository;
            _productRepository = productRepository;
            _orderRepository = orderRepository;
            _logService = logService;
            _customerRepository = customerRepository;
            _hostingEnvironment = hostingEnvironment;
        }

        [HttpGet]
        public IActionResult Dashboard(int year)
        {
            string pattern = "", shortPattern = "";
            Func<DateTime, DateTime> step;
            Func<DateTime, string> labelsFunc = x => x.ToString(shortPattern);

            if (year == 0) { year = DateTime.Now.Year; }

            var filter = new DataFilter();
            filter.From = new DateTime(year, 1, 1);
            filter.To = new DateTime(year, 12, 31).AddDays(1).AddSeconds(-1);
            
            pattern = "yyyy-MM-01T00:00";
            shortPattern = "MMMM";
            step = x => x.AddMonths(1);

            var dateRange = filter.From.RangeTo(filter.To, step);
            var defaultPoints1 = dateRange.ToDictionary(x => x.ToString(pattern), x => 0);
            var defaultPoints2 = dateRange.ToDictionary(x => x.ToString(pattern), x => 0);

            var newOrders = _orderRepository.GetAll().Where(x => x.CreatedDate >= filter.From && x.CreatedDate <= filter.To).ToList().
            GroupBy(key => key.CreatedDate.ToString(pattern)).ToDictionary(x => x.Key, x => x.Sum(it => it.Items.Count()));

            var continuedOrders = _orderRepository.GetAll().SelectMany(x => x.Items.Where(item => item.Intervals.Count > 1))
                .SelectMany(item => item.Intervals.OrderBy(interval => interval.CreatedDate).Skip(1).Where(x => x.CreatedDate >= filter.From && x.CreatedDate <= filter.To)).ToList().
                GroupBy(key => key.CreatedDate.ToString(pattern)).ToDictionary(x => x.Key, x => x.Count());

            newOrders.ToList().ForEach(x => defaultPoints1[x.Key] = x.Value);
            continuedOrders.ToList().ForEach(x => defaultPoints2[x.Key] = x.Value);

            var model = new ChartViewModel();
            model.AxisX = dateRange.Select(labelsFunc).ToArray();
            model.NewOrdersData = defaultPoints1.Select(x => x.Value).ToArray();
            model.ContinuedOrdersData = defaultPoints2.Select(x => x.Value).ToArray();
            model.TotalOrdersData = model.NewOrdersData.Zip(model.ContinuedOrdersData, (x, y) => x + y).ToArray();

            model.SelectedYear = year;
            model.Years = Enumerable.Range(StartYear, DateTime.Now.Year - StartYear + 1).ToArray();

            var dayBegin = DateTime.Now.Date;
            var dayEnd = dayBegin.AddDays(1).AddSeconds(-1);
            model.Today = new DailyOrderStatistics
            {
                New = _orderRepository.GetAll().Where(x => x.CreatedDate >= dayBegin && x.CreatedDate <= dayEnd).Count(),
                Continue = _orderRepository.GetAll().SelectMany(x => x.Items.Where(item => item.Intervals.Count > 1))
                .SelectMany(item => item.Intervals.OrderBy(interval => interval.CreatedDate).Skip(1).Where(x => x.CreatedDate >= dayBegin && x.CreatedDate <= dayEnd)).Count()
            };
            dayBegin = dayBegin.AddDays(-1);
            dayEnd = dayEnd.AddDays(-1);
            model.Yesterday = new DailyOrderStatistics
            {
                New = _orderRepository.GetAll().Where(x => x.CreatedDate >= dayBegin && x.CreatedDate <= dayEnd).Count(),
                Continue = _orderRepository.GetAll().SelectMany(x => x.Items.Where(item => item.Intervals.Count > 1))
                .SelectMany(item => item.Intervals.OrderBy(interval => interval.CreatedDate).Skip(1).Where(x => x.CreatedDate >= dayBegin && x.CreatedDate <= dayEnd)).Count()
            };

            return View(model);
        }

        //[HttpGet]
        //public IActionResult Test()
        //{
        //    var orders = _orderRepository.GetAll().OrderByDescending(x => x.CreatedDate);
        //    var initial = 1022;

        //    foreach (var order in orders)
        //    {
        //        order.ShortId = initial;
        //        if (initial > 0) {
        //            initial--;
        //        }
        //    }

        //    _orderRepository.Commit();

        //    return Ok();
        //}
    }
}
