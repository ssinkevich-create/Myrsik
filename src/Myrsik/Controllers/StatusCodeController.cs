using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Diagnostics;

namespace Myrsik.Controllers
{
    public class StatusCodeController : Controller
    {
        [Route("/StatusCode/{statusCode}")]
        public IActionResult Index(int statusCode)
        {
            //var reExecute = HttpContext.Features.Get<IStatusCodeReExecuteFeature>();

            //_logger.LogInformation($"Unexpected Status Code: {statusCode}, OriginalPath: {reExecute.OriginalPath}");
            return View(statusCode);

        }

        [Route("/StatusCode/Error")]
        public IActionResult Error()
        {
            return View();
        }

        [Route("/StatusCode/AccessDenied")]
        public IActionResult AccessDenied(string returnUrl = null)
        {
            @ViewData["ReturnUrl"] = returnUrl;

            return View();
        }
    }
}
