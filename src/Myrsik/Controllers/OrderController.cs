using System;
using System.Collections.Generic;
using System.Linq;
using System.IO;
using System.Text.RegularExpressions;

using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Authorization;

using AutoMapper;

using Myrsik.Services;
using Myrsik.ViewModels;
using Myrsik.Data.Models;
using Myrsik.Data.Common;
using Myrsik.Common;
using Myrsik.Filters;
using Myrsik.Extensions;
using Myrsik.Data.Interfaces;
using Myrsik.Data.Extensions;

namespace Myrsik.Controllers;

[Authorize(Roles = "Admin,Manager")]
public class OrderController : Controller
{
    private readonly IOrderRequestRepository _orderRequestRepository;
    private readonly IProductRepository _productRepository;
    private readonly IOrderRepository _orderRepository;
    private readonly ICustomerRepository _customerRepository;
    private readonly ILogService _logService;
    private readonly IHostingEnvironment _hostingEnvironment;
    private readonly IOrderCommentRepository _commentRepository;
    private readonly IIdentificationService _identificationService;
    private readonly IViberService _viberService;
    private readonly IMapper _mapper;

    public OrderController(IMapper mapper, IOrderRequestRepository orderRequestRepository, IProductRepository productRepository, IOrderRepository orderRepository, ILogService logService,
        ICustomerRepository customerRepository, IHostingEnvironment hostingEnvironment, IOrderCommentRepository commentRepository, 
        IIdentificationService identificationService, IViberService viberService)
    {
        _mapper = mapper;
        _orderRequestRepository = orderRequestRepository;
        _productRepository = productRepository;
        _orderRepository = orderRepository;
        _logService = logService;
        _customerRepository = customerRepository;
        _hostingEnvironment = hostingEnvironment;
        _commentRepository = commentRepository;
        _identificationService = identificationService;
        _viberService = viberService;
    }



    [AllowAnonymous]
    [HttpPost]
    [ServiceFilter(typeof(ValidateRecaptchaFilterAttribute))]
    [Route("/request")]
    public IActionResult CreateRequest(OrderRequestViewModel model)
    {
        if (!ModelState.IsValid)
        {
            return Json(new ApiResponse<String[]> { ErrorCode = ApiStatusCode.ValidationError, Message = ModelState.Errors(),
                Data = ModelState.Keys.Where(i => ModelState[i].Errors.Count > 0).ToArray()});
        }

        var product = _productRepository.FindById(model.ProductId, p => p.Category);
        var productSeoUrl = product.SeoUrl;
        if (!String.IsNullOrEmpty(product.ProductGroup))
        {
            product = _productRepository.FirstInGroup(product);
        }

        _orderRequestRepository.Add(new Data.Models.OrderRequest()
        {
            ProductId = product.Id,
            Name = model.Name,
            Comment = model.Comment,
            Phone = model.Phone
        });

        try
        {
            var relativeUrl = Url.RouteUrl("product", new { categoryName = product.Category.SeoUrl, productName = productSeoUrl });
            var url = $"{Request.Scheme}://{this.Request.Host}{relativeUrl}";
            var phone = $"+{model.Phone}";

#if DEBUG == false
                _viberService.SendMessage($"Новая заявка на:{Environment.NewLine}{product.Name}{Environment.NewLine}{Environment.NewLine}{phone}{Environment.NewLine}{model.Name}{Environment.NewLine}{model.Comment}{Environment.NewLine}{url}");
#endif
        }
        catch (Exception) { }
            
        return Json(new ApiResponse<object> { Message = "Ваша заявка принята", ErrorCode = ApiStatusCode.OK });
    }

    [HttpGet]
    public IActionResult Requests(OrderRequestFilter filter)
    {
        if (!Request.IsAjaxRequest())
            return View();

        int totalCount;
        int filteredCount;
        var requests = _orderRequestRepository.GetPagedList(filter, out filteredCount, out totalCount).ToList();

        var phones = requests.Select(x => x.Phone).ToArray();
        var customers = _customerRepository.FindBy(x => phones.Contains(x.Phone) || phones.Contains(x.SecondaryPhone)).ToList();

        var records = requests.Select(s => new
        {
            s.Id,
            s.Name,
            Product = s.Product.Name,
            Phone = s.Phone.FormatPhoneNumber(),
            Status = s.Status.ToString(),
            StatusText = s.Status.GetDisplayName(),
            CustomerId = customers.Where(c => c.Phone == s.Phone || c.SecondaryPhone == s.Phone).FirstOrDefault()?.Id.ToString(),
            CreatedDate = s.CreatedDate.ToString("yyyy.MM.dd HH:mm:ss")
        }).ToList();


        return Json(new
        {
            draw = filter.Draw,
            recordsTotal = totalCount,
            recordsFiltered = filteredCount,
            rows = records
        });
    }

    [HttpGet]
    public IActionResult Orders(RequestFilter filter)
    {
        if (!Request.IsAjaxRequest())
            return View();

        int totalCount;
        int filteredCount;

        if (filter.SortBy.ToLower() == "customername") { filter.SortBy = "Customer.LastName"; }
        if (filter.SortBy.ToLower() == "phone") { filter.SortBy = "Customer.Phone"; }

        var orders = _orderRepository.GetPagedList(filter, out filteredCount, out totalCount).ToList();
        var records = orders.Select(s => new
        {
            s.Id,
            CustomerName = String.Format("{0} {1} {2}", s.Customer.LastName, s.Customer.FirstName, s.Customer.MiddleName),
            Phone = s.Customer.Phone.FormatPhoneNumber(),
            Items = String.Join("<br/>", s.Items.Select(x => x.EndDate.HasValue ? "<s>" + x.Product.Name + "</s>" : x.Product.Name)),
            Expiration = String.Join("<br/>", s.Items.Select(x => x.EndDate.HasValue ? "<s>" + x.ExpirationDate.ToString("dd.MM.yyyy") + "</s>" : x.ExpirationDate.ToString("dd.MM.yyyy"))),
            Status = s.Status.ToString(),
            IsCompleted = s.IsCompleted,
            Color = s.Color
        }).ToList();

        return Json(new
        {
            draw = filter.Draw,
            recordsTotal = totalCount,
            recordsFiltered = filteredCount,
            rows = records
        });
    }

    [HttpGet]
    public IActionResult RequestView(Guid id)
    {
        var model = _orderRequestRepository.FindById(id);
        if (model == null)
        {
            return NotFound();
        }

        var viewModel = _mapper.Map<OrderRequestViewModel>(model);

        var product = _productRepository.FindById(model.ProductId, p => p.Category, p => p.Files, p => p.Prices);
        viewModel.Product = new ProductOverviewViewModel() {
            Name = product.Name,
            Category = product.Category.Name,
            CategoryUrl = product.Category.SeoUrl,
            Manufacturer = product.Manufacturer,
            Status = product.Status,
            SeoUrl = product.SeoUrl,
            Id = product.Id,
            Prices = product.Prices,
            PreviewPath = (product.Files != null && product.Files.Count() > 0) ? product.Files.OrderBy(f => f.Order).First().PreviewPath : "~/images/no-image.png",
            MinPrice = product.Prices.OrderBy(p => (double)p.Price / (double)p.Period).First()
        } ;

        return View(viewModel);
    }

    [HttpPost]
    public IActionResult RequestView(OrderRequestViewModel model)
    {
        model.Phone = Regex.Replace(model.Phone, "[^0-9]", "");

        if (!ModelState.IsValid)
        {
            return View(model);
        }

        var orderRequest = _orderRequestRepository.FindById(model.Id);
        if (orderRequest == null)
        {
            return NotFound();
        }

        try
        {
            orderRequest.Phone = model.Phone;
            orderRequest.Name = model.Name;
            orderRequest.Status = model.Status;
            orderRequest.Comment = model.Comment;

            _orderRequestRepository.Update(orderRequest);
            if (orderRequest.Status == OrderRequestStatus.Confirmed)
            {
                _productRepository.UpdateStatus(new[] { orderRequest.ProductId }, ProductStatus.Booked);
            }
            else if (orderRequest.Status == OrderRequestStatus.Closed)
            {
                var requests = _orderRequestRepository.FindBy(r => r.Status == OrderRequestStatus.Confirmed && r.ProductId == orderRequest.ProductId).Count();
                var activeOrder = _orderRepository.GetActiveOrder(orderRequest.ProductId);
                if (activeOrder == null && requests == 0 && orderRequest.Product.Status == ProductStatus.Booked)
                {
                    _productRepository.UpdateStatus(new[] { orderRequest.ProductId }, ProductStatus.Available);
                }
            }

            TempData.SetSuccessMessage(model.Name, "успешно изменен");
        }
        catch (Exception ex)
        {
            Log.Error(ex);
            TempData.SetErrorMessage(ex.Message);
        }

        return RedirectToAction("Requests");
    }

        
    [HttpGet]
    public IActionResult Create(Guid customerId)
    {
        var model = new OrderViewModel();

        if (customerId != Guid.Empty)
        {
            var customer = _customerRepository.FindById(customerId);
            if (customer != null)
            {
                model.CustomerId = customerId;
                model.CustomerName = String.Format("{0} {1} {2} ({3}; {4})", customer.LastName, customer.FirstName, customer.MiddleName, customer.Phone.FormatPhoneNumber(), customer.SecondaryPhone.FormatPhoneNumber());

                model.SelectedCustomer = new[] { new { Id = customerId, Name = model.CustomerName } }.ToSelectList();

                if (customer.PassportExpireDate.HasValue && DateTime.Now > customer.PassportExpireDate.Value)
                {
                    TempData.SetErrorMessage("Срок действия паспорта истек");
                }
            }
        }

        model.Items = new List<OrderDetails>();
        model.Items.Add(new OrderDetails() { Intervals = new List<PeriodPrice> { new PeriodPrice() } } );

        return View("Create", model);
    }

        
    [HttpPost]
    public IActionResult Create(OrderViewModel model)
    {
        if (!ModelState.IsValid)
        {
            return View("Create", model);
        }

        var customer = _customerRepository.FindById(model.CustomerId);
        if (customer != null && customer.PassportExpireDate.HasValue && DateTime.Now > customer.PassportExpireDate.Value)
        {
            TempData.SetErrorMessage("Срок действия паспорта истек");
            return View("Create", model);
        }

        var order = new Order();

        try
        {
            foreach (var item in model.Items)
            {
                var ids = item.Intervals.Select(x => x.Id);
                var periodPrices = _productRepository.PeriodPricesByIds(item.Intervals.Select(x => x.Id), item.ProductId);

                item.Intervals.Clear();
                item.Intervals.AddRange(periodPrices.Select(pr => new PeriodPrice { Period = pr.Period, PeriodType = pr.PeriodType, Price = pr.Price }));
            }

            order = _mapper.Map<Order>(model);

            if (!_orderRepository.CheckProductsStatus(order.Items.Select(x => x.ProductId)))
            {
                TempData.SetErrorMessage("Товары используются в активном заказе");
                return RedirectToAction("Create", new { customerId = model.CustomerId });
            }

            _orderRepository.Add(order);
            _productRepository.UpdateStatus(order.Items.Select(x => x.ProductId), ProductStatus.Booked);
            if (!String.IsNullOrEmpty(order.Comment))
            {
                _commentRepository.Add(new OrderComment() { OrderId = order.Id, Comment = order.Comment, UserId = _identificationService.GetUserId() });
            }

            TempData.SetSuccessMessage("Заказ создан успешно");
        }
        catch (Exception ex)
        {
            Log.Error(ex);
            TempData.SetErrorMessage(ex.Message);
            return RedirectToAction("Create", new { customerId = model.CustomerId });
        }

        return RedirectToAction("Edit", new { id = order.Id });
    }

        
    [HttpGet]
    public IActionResult Edit(Guid id)
    {
        var model = _orderRepository.FindById(id);
        if (model == null)
        {
            return NotFound();
        }

        var viewModel = _mapper.Map<OrderViewModel>(model);
        var customer = _mapper.Map<CustomerViewModel>(_customerRepository.FindById(viewModel.CustomerId));
        foreach (var item in model.Items)
        {
            item.Intervals = item.Intervals.OrderBy(x => x.CreatedDate).ToList();
        }
        viewModel.CustomerName = String.Format("{0} ({1}; {2})", customer.FullName, customer.Phone.FormatPhoneNumber(), customer.SecondaryPhone.FormatPhoneNumber());


        //model.Items = new List<OrderDetails>();
        //model.Items.Add(new OrderDetails() { Intervals = new List<PeriodPrice> { new PeriodPrice() } });

        return View("Edit", viewModel);
    }


    [HttpPost]
    public IActionResult Edit(OrderViewModel model)
    {
        var order = _orderRepository.FindById(model.Id);
        if (order == null)
        {
            return NotFound();
        }

        try
        {
            //order = Mapper.Map(model, order);
            var itemsToDelete = new List<Guid>();

            foreach (var item in order.Items)
            {
                item.Intervals = item.Intervals.OrderBy(x => x.CreatedDate).ToList();

                var originalIntervals = _orderRepository.PeriodPricesForOrder(item.Id).Select(x => x.Id).ToList();
                var modifiedIntervals = model.Items.First(or => or.Id == item.Id).Intervals.Where(x => !originalIntervals.Any(y => y == x.Id)).Select(x => x.Id).ToList();
                var deletedIntervals = originalIntervals.Where(x => !model.Items.First(or => or.Id == item.Id).Intervals.Any(y => y.Id == x)).Select(x => x).ToList();

                item.Intervals.RemoveAll(pr => !originalIntervals.Any(id => pr.Id == id));

                var periodPrices = _productRepository.PeriodPricesByIds(modifiedIntervals, item.ProductId);
                item.Intervals.AddRange(periodPrices.Select(pr => new PeriodPrice {
                    Id = Guid.NewGuid(), Period = pr.Period, PeriodType = pr.PeriodType, Price = pr.Price, OrderDetailsId = item.Id
                }));

                var oldPrices = item.ProductPrices.Where(pr => modifiedIntervals.Contains(pr.Id));
                item.Intervals.AddRange(oldPrices.Select(pr => new PeriodPrice
                {
                    Id = Guid.NewGuid(),
                    Period = pr.Period,
                    PeriodType = pr.PeriodType,
                    Price = pr.Price,
                    OrderDetailsId = item.Id
                }));

                item.Intervals.RemoveAll(pr => deletedIntervals.Any(id => pr.Id == id));
                item.EndDate = model.Items.First(x => x.Id == item.Id).EndDate;
                item.StartDate = model.Items.First(x => x.Id == item.Id).StartDate;

                itemsToDelete.AddRange(deletedIntervals);
            }
                
            order.Comment = model.Comment;
            order.Status = model.Status;
            _orderRepository.Update(order);
            _productRepository.DeletePeriodPricesByIds(itemsToDelete);

            TempData.SetSuccessMessage("", "Заказ успешно изменен");
        }
        catch (Exception ex)
        {
            Log.Error(ex);
            TempData.SetErrorMessage(ex.Message);
        }

            
        return RedirectToAction("Edit", new { Id = model.Id });
    }

    [Authorize(Roles = "Admin")]
    [HttpGet]
    public IActionResult Delete(Guid id)
    {
        var order = _orderRepository.FindById(id);
        if (order == null)
        {
            return NotFound();
        }

        try
        {
            _orderRepository.Delete(order);

            TempData.SetSuccessMessage("", "Заказ успешно удален");
        }
        catch (Exception ex)
        {
            Log.Error(ex);
            TempData.SetErrorMessage(ex.Message);
        }

        return RedirectToAction("Orders");
    }

    [Authorize(Roles = "Admin")]
    [HttpGet]
    public IActionResult DeleteProduct(Guid id)
    {
        var orderDetails = _orderRepository.FindDetailsById(id);
        if (orderDetails == null)
        {
            return NotFound();
        }

        try
        {
            _orderRepository.DeleteProductFromOrder(orderDetails);

            TempData.SetSuccessMessage("", "Товар успешно удален из заказа");
        }
        catch (Exception ex)
        {
            Log.Error(ex);
            TempData.SetErrorMessage(ex.Message);
        }

        return RedirectToAction("Edit", "Order", new { id = orderDetails.OrderId});
    }


    [HttpGet]
    public IActionResult Close(Guid id)
    {
        var order = _orderRepository.FindById(id);
        if (order == null)
        {
            return NotFound();
        }

        try
        {
            if (!order.IsCompleted)
            {
                TempData.SetErrorMessage("End date not set");
                return RedirectToAction("Orders");
            }

            _orderRepository.Close(order);
            TempData.SetSuccessMessage("Заказ успешно закрыт");

        }
        catch (Exception ex)
        {
            Log.Error(ex);
            TempData.SetErrorMessage(ex.Message);
        }

        return RedirectToAction("Orders");
    }

    [HttpPost]
    public IActionResult Color(OrderColorViewModel model)
    {
        var order = _orderRepository.FindById(model.OrderId);
        if (order == null)
        {
            return NotFound();
        }

        try
        {
            order.Color = model.Color;
            _orderRepository.Update(order);

            return Json(new { Success = true });

        }
        catch (Exception ex)
        {
            Log.Error(ex);
            TempData.SetErrorMessage(ex.Message);
            return Json(new { Success = false, Error = ex.Message });
        }
    }

    public IActionResult GenerateDoc(Guid id)
    {
        var order = _orderRepository.FindById(id);
        var customer = _customerRepository.FindById(order.CustomerId);

        var fileName = Path.Combine(_hostingEnvironment.WebRootPath, "word\\template.docx");
        var bytes = System.IO.File.ReadAllBytes(fileName);
        var resultBytes = WordService.FillDocument(bytes, order, customer);

        return File(resultBytes, "application/vnd.openxmlformats-officedocument.wordprocessingml.document", "dogovor.docx");
    }


    [HttpGet]
    public IActionResult Customer(Guid id)
    {
        var customer = _customerRepository.FindById(id);
        if (customer == null)
        {
            return NotFound();
        }

        var viewModel = new CustomerHistoryViewModel();
        viewModel.CustomerId = customer.Id;
        viewModel.FirstName = customer.FirstName;
        viewModel.LastName = customer.LastName;
        viewModel.MiddleName = customer.MiddleName;

        viewModel.Orders = _orderRepository.OrdersForCustomer(customer.Id).ToList();

        return View("Customer", viewModel);
    }

    [HttpGet]
    public IActionResult Product(Guid id)
    {
        var product = _productRepository.FindById(id);
        if (product == null)
        {
            return NotFound();
        }

        var viewModel = new ProductHistoryViewModel();
        viewModel.ProductId = product.Id;
        viewModel.Name = product.Name;

        viewModel.Orders = _orderRepository.OrdersForProduct(product.Id).ToList();

        return View("Product", viewModel);
    }
}