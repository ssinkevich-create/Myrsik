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

namespace Myrsik.Controllers
{
    [Authorize(Roles = "Admin")]
    public class CategoryController : Controller
    {
        private readonly ICategoryRepository _categoryRepository;
        private readonly IMapper _mapper;

        public CategoryController(IMapper mapper, ICategoryRepository categoryRepository)
        {
            _mapper = mapper;
            _categoryRepository = categoryRepository;
        }

        [HttpGet]
        public IActionResult Index(RequestFilter filter)
        {
            if (!Request.IsAjaxRequest())
                return View();

            int totalCount;
            int filteredCount;
            var categorys = _categoryRepository.GetPagedList(filter, out filteredCount, out totalCount).ToList();
            var records = categorys.Select(s => new
            {
                s.Id,
                s.Name,
                s.SeoUrl,
                UpdatedDate = s.UpdatedDate.ToString()
            }).ToList();

            return Json(new
            {
                draw = filter.Draw,
                recordsTotal = totalCount,
                recordsFiltered = filteredCount,
                rows = records
            });
        }

        // GET: /Categories/Create
        [HttpGet]
        public IActionResult Create()
        {
            var model = new CategoryViewModel();
            ViewBag.Icons = CategoryIcons.Icons.ToSelectList();
            ViewBag.Categories = _categoryRepository.GetAll().Where(x => !x.IsDeleted).Append(new Category()).OrderBy(x => x.Name).ToSelectList();

            return View("Edit", model);
        }

        // POST: /Categories/Create
        [HttpPost]
        public IActionResult Create(CategoryViewModel model)
        {
            ViewBag.Icons = CategoryIcons.Icons.ToSelectList();
            ViewBag.Categories = _categoryRepository.GetAll().Where(x => !x.IsDeleted).Append(new Category()).OrderBy(x => x.Name).ToSelectList();

            if (!ModelState.IsValid)
            {
                return View("Edit", model);
            }

            try
            {
                if (model.RecomendedCategoryId.HasValue && model.RecomendedCategoryId.Value == Guid.Empty)
                {
                    model.RecomendedCategoryId = null;
                }

                _categoryRepository.Add(new Category()
                {
                    Name = model.Name,
                    SeoUrl = model.SeoUrl,
                    SeoDescription = model.SeoDescription,
                    SeoTitle = model.SeoTitle,
                    SeoHeader = model.SeoHeader,
                    SeoKeywords = model.SeoKeywords,
                    Icon = model.Icon,
                    Description = model.Description,
                    RecomendedCategoryId = model.RecomendedCategoryId
                });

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
            var model = _categoryRepository.FindById(id);
            if (model == null)
            {
                return NotFound();
            }

            var viewModel = _mapper.Map<CategoryViewModel>(model);
            ViewBag.Icons = CategoryIcons.Icons.ToSelectList();
            ViewBag.Categories = _categoryRepository.GetAll().Where(x => !x.IsDeleted && x.Id != id).Append(new Category()).OrderBy(x => x.Name).ToSelectList();

            return View(viewModel);
        }

        [HttpPost]
        public IActionResult Edit(CategoryViewModel model)
        {
            if (!ModelState.IsValid)
            {
                ViewBag.Icons = CategoryIcons.Icons.ToSelectList();
                ViewBag.Categories = _categoryRepository.GetAll().Where(x => !x.IsDeleted && x.Id != model.Id).Append(new Category()).OrderBy(x => x.Name).ToSelectList();
                return View(model);
            }

            var category = _categoryRepository.FindById(model.Id);
            if (category == null)
            {
                return NotFound();
            }

            try
            {
                if (model.RecomendedCategoryId.HasValue && model.RecomendedCategoryId.Value == Guid.Empty)
                {
                    model.RecomendedCategoryId = null;
                }

                category.Name = model.Name;
                category.SeoUrl = model.SeoUrl;
                category.Description = model.Description;
                category.Icon = model.Icon;
                category.SeoDescription = model.SeoDescription;
                category.SeoTitle = model.SeoTitle;
                category.SeoHeader = model.SeoHeader;
                category.SeoKeywords = model.SeoKeywords;
                category.RecomendedCategoryId = model.RecomendedCategoryId;
                _categoryRepository.Update(category);

                TempData.SetSuccessMessage(model.Name, "successfully changed");
            }
            catch (Exception ex)
            {
                Log.Error(ex);
                TempData.SetErrorMessage(ex.Message);
            }

            return RedirectToAction("Index");
        }

        [HttpGet]
        public IActionResult Delete(Guid id)
        {
            var category = _categoryRepository.FindById(id);
            if (category == null)
            {
                return NotFound();
            }

            try
            {
                _categoryRepository.Delete(category);

                TempData.SetSuccessMessage(category.Name, "was successfully deleted");
            }
            catch (Exception ex)
            {
                Log.Error(ex);
                TempData.SetErrorMessage(ex.Message);
            }

            return RedirectToAction("Index");
        }
    }
}
