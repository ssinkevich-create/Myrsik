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
using Myrsik.Data.Extensions;


namespace Myrsik.Controllers
{
    [Authorize(Roles = "Admin,Manager")]
    public class CustomerController : Controller
    {
        private readonly ICustomerRepository _customerRepository;
        private readonly IMapper _mapper;

        public CustomerController(IMapper mapper, ICustomerRepository customerRepository)
        {
            _mapper = mapper;
            _customerRepository = customerRepository;
        }

        [HttpGet]
        public IActionResult Index(RequestFilter filter)
        {
            if (!Request.IsAjaxRequest())
                return View();

            int totalCount;
            int filteredCount;
            var customers = _customerRepository.GetPagedList(filter, out filteredCount, out totalCount).ToList();
            var records = customers.Select(s => new
            {
                s.Id,
                s.FirstName,
                s.LastName,
                s.MiddleName,
                Phone = s.Phone.FormatPhoneNumber(),
                SecondaryPhone = s.SecondaryPhone.FormatPhoneNumber(),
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
            var model = new CustomerViewModel();

            return View("Edit", model);
        }

        // POST: /Categories/Create
        [HttpPost]
        public IActionResult Create(CustomerViewModel model)
        {
            model.Phone = model.Phone.TrimPhoneNumber();
            model.SecondaryPhone = model.SecondaryPhone.TrimPhoneNumber();

            ModelState.Clear();
            TryValidateModel(model);

            if (!ModelState.IsValid)
            {
                return View("Edit", model);
            }

            var existingCustomer = _customerRepository.FindBy(x => x.FirstName == model.FirstName && x.LastName == model.LastName &&
            x.MiddleName == model.MiddleName && x.PassportNo == model.PassportNo).Any();
            if (existingCustomer)
            {
                TempData.SetErrorMessage(string.Format("Customer <b>{0}</b> already exists", model.FullName));
                return RedirectToAction("Index");
            }

            try
            {
                var customer = _mapper.Map<Customer>(model);
                _customerRepository.Add(customer);

                TempData.SetSuccessMessage(model.FullName, "successfully added");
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
            var model = _customerRepository.FindById(id);
            if (model == null)
            {
                return NotFound();
            }

            var viewModel = _mapper.Map<CustomerViewModel>(model);

            return View(viewModel);
        }

        [HttpPost]
        public IActionResult Edit(CustomerViewModel model)
        {
            model.Phone = model.Phone.TrimPhoneNumber();
            model.SecondaryPhone = model.SecondaryPhone.TrimPhoneNumber();

            ModelState.Clear();
            TryValidateModel(model);

            if (!ModelState.IsValid)
            {
                return View(model);
            }

            var customer = _customerRepository.FindById(model.Id);
            if (customer == null)
            {
                return NotFound();
            }

            try
            {
                customer = _mapper.Map(model, customer);
                _customerRepository.Update(customer);

                TempData.SetSuccessMessage(model.FullName, "successfully changed");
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
            var customer = _customerRepository.FindById(id);
            if (customer == null)
            {
                return NotFound();
            }

            try
            {
                _customerRepository.Delete(customer);

                TempData.SetSuccessMessage(customer.LastName, "was successfully deleted");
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
