using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Authorization;

using Myrsik.Data.Interfaces;
using Myrsik.Data.Common;
using Myrsik.ViewModels;
using Myrsik.Data.Models;
using AutoMapper;
using Myrsik.Extensions;
using Microsoft.AspNetCore.Http;
using System.IO;
using Microsoft.AspNetCore.Hosting;
using Myrsik.Common;
using Microsoft.EntityFrameworkCore.ChangeTracking;
using Microsoft.EntityFrameworkCore;
using Myrsik.Services;

namespace Myrsik.Controllers
{
    [Authorize(Roles = "Admin,Manager")]
    public class ProductController : Controller
    {
        public const String UploadFolder = @"Upload\products";

        private readonly ICategoryRepository _categoryRepository;
        private readonly IProductRepository _productRepository;
        private readonly IHostingEnvironment _hostingEnvironment;
        private readonly IMapper _mapper;
        //private readonly IPeriodPriceRepository _periodPriceRepository;

        public ProductController(IMapper mapper, ICategoryRepository categoryRepository, IProductRepository productRepository, IHostingEnvironment hostingEnvironment)
        {
            _mapper = mapper;
            _categoryRepository = categoryRepository;
            _productRepository = productRepository;
            _hostingEnvironment = hostingEnvironment;
        }

        [HttpGet]
        public IActionResult Index(RequestFilter filter)
        {
            if (!Request.IsAjaxRequest())
                return View();

            int totalCount;
            int filteredCount;
            var products = _productRepository.GetPagedList(filter, out filteredCount, out totalCount, p => p.Category, p => p.Prices, p => p.Files).ToList();
            var records = products.Select(s => new
            {
                s.Id,
                s.Name,
                Category = new CategoryViewModel { Name = s.Category.Name, Id = s.Category.Id },
                s.Manufacturer,
                Status = s.Status.ToString(),
                StatusText = s.Status.GetDisplayName(),
                Intervals = s.Prices,
                PreviewPath = s.Files.OrderBy(f => f.Order).FirstOrDefault()?.PreviewPath ?? Url.Content("~/images/no-image.png")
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
        public IActionResult ForOrder(RequestFilter filter)
        {
            if (!Request.IsAjaxRequest())
                return View();

            int totalCount;
            int filteredCount;
            var products = _productRepository.GetPagedListForOrder(filter, out filteredCount, out totalCount, p => p.Category, p => p.Prices, p => p.Files).ToList();
            var records = products.Select(s => new
            {
                s.Id,
                s.Name,
                Category = new CategoryViewModel { Name = s.Category.Name, Id = s.Category.Id },
                s.Manufacturer,
                Status = s.Status.ToString(),
                Intervals = s.Prices.OrderBy(p => p.PeriodType).ThenBy(p => p.Period),
                PreviewPath = s.Files.OrderBy(f => f.Order).FirstOrDefault()?.PreviewPath ?? Url.Content("~/images/no-image.png")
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
        [Authorize(Roles = "Admin")]
        public IActionResult Create()
        {
            var model = new ProductViewModel();

            ViewBag.Categories = _categoryRepository.GetAll().OrderBy(c => c.Name).ToSelectList();

            return View("Edit", model);
        }

        
        [HttpPost]
        [Authorize(Roles = "Admin")]
        public IActionResult Create(ProductViewModel model)
        {
            if (!ModelState.IsValid)
            {
                ViewBag.Categories = _categoryRepository.GetAll().OrderBy(c => c.Name).ToSelectList();
                return View("Edit", model);
            }

            try
            {
                var product = _mapper.Map<Product>(model);
                product.Prices = model.Prices;
                product.Category = _categoryRepository.FindById(model.CategoryId);

                var ids = model.Files.Where(x => !x.IsNew).Select(x => x.Id).ToList();
                product.Files = _productRepository.FilesByIds(ids).ToList();

                _productRepository.Add(product);

                TempData.SetSuccessMessage(model.Name, "successfully added");
            }
            catch (Exception ex)
            {
                Log.Error(ex);
                TempData.SetErrorMessage(ex.Message);
            }

            return RedirectToAction("Index");
        }

        [HttpGet]
        
        public IActionResult Edit(Guid id)
        {
            var model = _productRepository.FindById(id, prop => prop.Prices, prop => prop.Files);
            if (model == null)
            {
                return NotFound();
            }

            var viewModel = _mapper.Map<ProductViewModel>(model);
            var existingFiles = model.Files.Select(x => _mapper.Map<FileViewModel>(x)).ToList();
            viewModel.Files = existingFiles.Concat(viewModel.Files.Where(x => !existingFiles.Any(f => f.Order == x.Order))).OrderBy(x => x.Order).ToList();

            ViewBag.Categories = _categoryRepository.GetAll()
                .Select(x => new { Id = x.Id, Name = x.IsDeleted ? String.Format("{0} (DELETED)", x.Name) : x.Name })
                .OrderBy(c => c.Name)
                .ToSelectList(selectedValue: viewModel.CategoryId);

            if (model.IsDeleted)
            {
                return View("View", viewModel);
            }

            Microsoft.Extensions.Primitives.StringValues referer;
            HttpContext.Request.Headers.TryGetValue("Referer", out referer);
            if (!String.IsNullOrEmpty(referer.FirstOrDefault()))
            {
                TempData["ProductReferer"] = referer.FirstOrDefault();
            }

            return View(viewModel);
        }

        [HttpPost]
        [Authorize(Roles = "Admin,Manager")]
        public IActionResult Edit(ProductViewModel model)
        {
            if (!ModelState.IsValid)
            {
                ViewBag.Categories = _categoryRepository.GetAll()
                    .Select(x => new { Id = x.Id, Name = x.IsDeleted ? String.Format("{0} (DELETED)", x.Name) : x.Name })
                    .OrderBy(c => c.Name)
                    .ToSelectList(selectedValue: model.CategoryId);
                return View(model);
            }

            var product = _productRepository.FindById(model.Id, prop => prop.Prices, prop => prop.Files);
            if (product == null)
            {
                return NotFound();
            }

            if (product.IsDeleted)
            {
                TempData.SetErrorMessage("Unable to edit deleted product");
                return RedirectToAction("Index");
            }

            try
            {
                product = _mapper.Map(model, product);

                product.Prices.RemoveAll(pr => !model.Prices.Any(p => p.Id == pr.Id));
                product.Prices.ForEach((item) => {
                    var updatedItem = model.Prices.First(x => x.Id == item.Id);
                    item.Period = updatedItem.Period;
                    item.Price = updatedItem.Price;
                    item.PeriodType = updatedItem.PeriodType;
                });
                product.Prices.AddRange(model.Prices.Where(p => p.Id == Guid.Empty));

                var ids = model.Files.Where(x => !x.IsNew).Select(x => x.Id).ToList();
                product.Files.Clear();
                product.Files.AddRange(_productRepository.FilesByIds(ids).ToList());

                _productRepository.Update(product);

                TempData.SetSuccessMessage(model.Name, "successfully changed");
            }
            catch (Exception ex)
            {
                Log.Error(ex);
                TempData.SetErrorMessage(ex.Message);
            }

            var referer = TempData["ProductReferer"] as string;
            if (!String.IsNullOrEmpty(referer))
            {
                return Redirect(referer);
            }

            if (User.IsInRole("Manager"))
            {
                return RedirectToAction("Orders", "Order");
            }

            return RedirectToAction("Index");
        }

        [HttpGet]
        [Authorize(Roles = "Admin")]
        public IActionResult Copy(Guid id)
        {
            var model = _productRepository.FindById(id, prop => prop.Prices, prop => prop.Files);
            if (model == null)
            {
                return NotFound();
            }

            var viewModel = _mapper.Map<ProductViewModel>(model);
            viewModel.Id = Guid.Empty;

            var files = model.Files.Select(x => new Data.Models.File()
            {
                FileName = x.FileName,
                Order = x.Order,
                PreviewPath = x.PreviewPath,
                Path = x.Path,
                SharePath = x.SharePath
            }).ToList();

            foreach (var fileEntity in files)
            {
                _productRepository.SaveFile(fileEntity);
            }

            var existingFiles = files.Select(x => _mapper.Map<FileViewModel>(x)).ToList();
            viewModel.Files = existingFiles.Concat(viewModel.Files.Where(x => !existingFiles.Any(f => f.Order == x.Order))).OrderBy(x => x.Order).ToList();
            viewModel.Prices = viewModel.Prices.Select(pr => new PeriodPrice { Period = pr.Period, Price = pr.Price, PeriodType = pr.PeriodType }).ToList();
            ViewBag.Categories = _categoryRepository.GetAll().ToSelectList(selectedValue: viewModel.CategoryId);

            return View("Edit", viewModel);
        }


        [HttpGet]
        [Authorize(Roles = "Admin")]
        public IActionResult Delete(Guid id)
        {
            var product = _productRepository.FindById(id);
            if (product == null)
            {
                return NotFound();
            }

            try
            {
                _productRepository.Delete(product);

                TempData.SetSuccessMessage(product.Name, "was successfully deleted");
            }
            catch (Exception ex)
            {
                Log.Error(ex);
                TempData.SetErrorMessage(ex.Message);
            }

            return RedirectToAction("Index");
        }

        [HttpPost]
        [Authorize(Roles = "Admin")]
        public IActionResult Upload(IFormFile file, int order)
        {
            try
            {
                var fileName = Guid.NewGuid().ToString().Replace("-", "").Substring(0, 10);
                var folderPath = Path.Combine(_hostingEnvironment.WebRootPath, UploadFolder);

                using (var stream = file.OpenReadStream())
                {
                    ImageHelper.SaveImageWithPreview(stream, folderPath, fileName);

                    if (order == 1)
                    {
                        ImageHelper.CreateShareImage(stream, folderPath, fileName);
                    }
                }

                var originalFileName = file.FileName.Length > 50 ? file.FileName.Substring(0, 50) : file.FileName;
                var fileEntity = new Data.Models.File()
                {
                    FileName = originalFileName,
                    Order = order,
                    PreviewPath = Url.Content("~/upload/products/preview/" + fileName + ".jpeg"),
                    Path = Url.Content("~/upload/products/large/" + fileName + ".jpeg"),
                    SharePath = Url.Content("~/upload/products/share/" + fileName + ".jpeg")
                };

                _productRepository.SaveFile(fileEntity);

                return Json(new ApiResponse<FileViewModel> { ErrorCode = ApiStatusCode.OK, Data = _mapper.Map<FileViewModel>(fileEntity) });
            }
            catch (Exception ex)
            {
                Log.Error(ex);
                return Json(new ApiResponse<String> { ErrorCode = ApiStatusCode.FileUploadError, Message = ex.Message });
            }
        }

        [HttpPost]
        [Authorize(Roles = "Admin")]
        public IActionResult Prices(IFormFile file)
        {
            try
            {
                using (var stream = file.OpenReadStream())
                {
                    var productRows = ExcelService.ImportPrices(stream);
                    foreach (var row in productRows)
                    {
                        var products = _productRepository.FindByName(row.ProductName, pr => pr.Prices).ToList();
                        foreach (var product in products)
                        {
                            product.Prices.Clear();
                            product.Prices.AddRange(row.Prices.Select(price => {
                                var item = new PeriodPrice();
                                var space = price.Key.IndexOf(' ');
                                item.Period = Convert.ToInt32(price.Key.Substring(0, space));
                                item.Price = Convert.ToInt32(price.Value);
                                item.PeriodType = (PeriodType)Enum.Parse(typeof(PeriodType), price.Key.Substring(space + 1));
                                return item;
                            }));

                            _productRepository.Update(product);
                        }
                    }
                }

                return Json(new ApiResponse<bool> { ErrorCode = ApiStatusCode.OK, Message = "Цены успешно обновлены"  });
            }
            catch (Exception ex)
            {
                Log.Error(ex);
                return Json(new ApiResponse<bool> { ErrorCode = ApiStatusCode.FileUploadError, Message = ex.Message });
            }
        }

        //[HttpGet]
        //public IActionResult GenerateShare()
        //{
        //    var folderPath = Path.Combine(_hostingEnvironment.WebRootPath, UploadFolder);

        //    foreach (var file in _productRepository.Context.Files.Where(f => f.Order == 1).ToList())
        //    {
        //        var fileName = file.Path.Replace("/upload/products/large/", "").Replace(".jpeg", "");

        //        if (System.IO.File.Exists(Path.Combine(folderPath, "share", fileName + ".jpeg")))
        //        {
        //            System.IO.File.Delete(Path.Combine(folderPath, "share", fileName + ".jpeg"));
        //        }

        //        try
        //        {
        //            var path = Path.Combine(folderPath, "large", fileName + ".jpeg");
        //            using (Stream stream = System.IO.File.OpenRead(path))
        //            {
        //                ImageHelper.CreateShareImage(stream, folderPath, fileName);
        //            }

        //            file.SharePath = Url.Content("~/upload/products/share/" + fileName + ".jpeg");

        //            EntityEntry dbEntityEntry = _productRepository.Context.Entry<Myrsik.Data.Models.File>(file);
        //            dbEntityEntry.State = EntityState.Modified;

        //        }
        //        catch (Exception ex)
        //        {
        //            Log.Error(ex);
        //            TempData.SetErrorMessage(ex.Message);
        //        }

        //        _productRepository.Context.SaveChanges();
        //    }
        //    return RedirectToAction("Index");
        //}
    }
}
