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
    public class UserController : Controller
    {
        private readonly IUserRepository _userRepository;
        private readonly IRoleRepository _roleRepository;
        private readonly IMapper _mapper;

        public UserController(IMapper mapper, IUserRepository userRepository, IRoleRepository roleRepository)
        {
            _mapper = mapper;
            _userRepository = userRepository;
            _roleRepository = roleRepository;
        }

        [HttpGet]
        public IActionResult Index(RequestFilter filter)
        {
            if (!Request.IsAjaxRequest())
                return View();

            int totalCount;
            int filteredCount;
            var users = _userRepository.GetPagedList(filter, out filteredCount, out totalCount).ToList();
            var records = users.Select(s => new
            {
                s.Id,
                s.Login,
                s.IsActive,
                s.IsDeleted,
                Roles = String.Join(", ", s.UserRoles.Select(x => x.Role.Name))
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
            var model = new UserViewModel();

            ViewBag.Roles = _roleRepository.GetAll().ToSelectList();

            return View("Create", model);
        }

        // POST: /Categories/Create
        [HttpPost]
        public IActionResult Create(UserViewModel model)
        {
            if (!ModelState.IsValid)
            {
                ViewBag.Roles = _roleRepository.GetAll().ToSelectList();

                return View("Create", model);
            }

            try
            {
                var user = new User()
                {
                    Login = model.UserLogin,
                    Password = Utils.HashPassword(model.UserPassword),
                    IsActive = model.IsActive
                };
                user.UserRoles = model.RolesId.Select(r => new UserRoles() { Id = r }).ToList();
                _userRepository.Add(user);

                TempData.SetSuccessMessage(model.UserLogin, "successfully added");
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
            var model = _userRepository.FindById(id);
            if (model == null)
            {
                return NotFound();
            }

            var viewModel = _mapper.Map<UserEditViewModel>(model);
            ViewBag.Roles = _roleRepository.GetAll().ToMultiSelectList(selectedValues: viewModel.RolesId);

            return View(viewModel);
        }

        [HttpPost]
        public IActionResult Edit(UserEditViewModel model)
        {
            if (!ModelState.IsValid)
            {
                ViewBag.Roles = _roleRepository.GetAll().ToMultiSelectList(selectedValues: model.RolesId);
                return View(model);
            }

            var user = _userRepository.FindById(model.Id);
            if (user == null)
            {
                return NotFound();
            }

            try
            {
                user.Login = model.Login;
                user.IsActive = model.IsActive;
                user.UserRoles = model.RolesId.Select(r => new UserRoles() { Id = r }).ToList();
                _userRepository.Update(user);

                TempData.SetSuccessMessage(model.Login, "successfully changed");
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
            var user = _userRepository.FindById(id);
            if (user == null)
            {
                return NotFound();
            }

            try
            {
                _userRepository.Delete(user);

                TempData.SetSuccessMessage(user.Login, "was successfully deleted");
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
