using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Authorization;

using Myrsik.Data.Interfaces;
using Myrsik.ViewModels;
using System.Security.Claims;
using Myrsik.Data.Common;
using Myrsik.Extensions;
using Microsoft.AspNetCore.Authentication;



namespace Myrsik.Controllers
{
    public class AdminController : Controller
    {
        private readonly IUserRepository _userRepository;
        private readonly IProductRepository _productRepository;
        private readonly ICategoryRepository _categoryRepository;
        private readonly ICustomerRepository _customerRepository;
        private readonly IIdentificationService _identificationService;

        public AdminController(IUserRepository userRepository, IProductRepository productRepository, ICategoryRepository categoryRepository,
            ICustomerRepository customerRepository, IIdentificationService identificationService)
        {
            _userRepository = userRepository;
            _productRepository = productRepository;
            _categoryRepository = categoryRepository;
            _customerRepository = customerRepository;
            _identificationService = identificationService;
        }

        [HttpGet]
        [AllowAnonymous]
        public IActionResult Login(string returnUrl = null)
        {
            ViewData["ReturnUrl"] = returnUrl;
            return View();
        }

        [HttpPost]
        [AllowAnonymous]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Login(LoginViewModel model, string returnUrl = null)
        {
            ViewData["ReturnUrl"] = returnUrl;
            if (ModelState.IsValid)
            {
                var user = _userRepository.FindUser(model.Login, Utils.HashPassword(model.Password));
                if (user != null)
                {
                    var claims = new List<Claim>() {
                            new Claim(ClaimsIdentity.DefaultNameClaimType, user.Login),
                            new Claim(ClaimTypes.Sid, $"{user.Id}")
                    };

                    foreach (var role in user.UserRoles)
                    {
                        claims.Add(new Claim(ClaimsIdentity.DefaultRoleClaimType, role.Role.Name));
                    }

                    ClaimsIdentity identity = new ClaimsIdentity(claims, "ApplicationCookie", ClaimsIdentity.DefaultNameClaimType, ClaimsIdentity.DefaultRoleClaimType);
                    var principal = new ClaimsPrincipal(identity);

                    await HttpContext.SignInAsync("Cookies", principal, new AuthenticationProperties
                    {
                        IsPersistent = model.RememberMe,
                        IssuedUtc = DateTime.UtcNow,
                        ExpiresUtc = DateTime.UtcNow.AddDays(5)
                    });

                    return RedirectToLocal(returnUrl);
                }
            }
            return View(model);
        }

        [HttpGet]
        [AllowAnonymous]
        public async Task<IActionResult> Logout()
        {
            await HttpContext.SignOutAsync("Cookies");

            return RedirectToAction("Login");
        }

        private IActionResult RedirectToLocal(string returnUrl)
        {
            if (Url.IsLocalUrl(returnUrl))
            {
                return Redirect(returnUrl);
            }
            else
            {
                return RedirectToAction("Orders", "Order");
            }
        }

        [HttpGet]
        [Authorize]
        public IActionResult Profile()
        {
            return View();
        }

        [HttpPost]
        [Authorize]
        public IActionResult ChangePassword(ChangePasswordViewModel model)
        {
            if (!ModelState.IsValid)
                return View("Profile", model);

            var user = _userRepository.FindById(_identificationService.GetUserId());
            if (user == null)
                return NotFound();

            if (String.IsNullOrEmpty(model.OldPassword) || user.Password != Utils.HashPassword(model.OldPassword))
            {
                ModelState.AddModelError("OldPassword", "Old password is incorrect");
                return View("Profile", model);
            }


            try
            {
                user.Password = Utils.HashPassword(model.NewPassword);
                _userRepository.Update(user);

                TempData.SetSuccessMessage("Password was successfully changed");
            }
            catch (Exception ex)
            {
                Log.Error(ex);
                TempData.SetErrorMessage(ex.Message);
            }

            return RedirectToAction("Profile", "Admin");
        }
    }
}
