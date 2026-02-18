using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Razor.TagHelpers;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace Myrsik.TagHelpers
{
    [HtmlTargetElement(Attributes = "asp-roles")]
    public class AuthorizationPolicyTagHelper : TagHelper
    {
        private readonly IHttpContextAccessor _httpContextAccessor;

        public AuthorizationPolicyTagHelper(IHttpContextAccessor httpContextAccessor)
        {
            _httpContextAccessor = httpContextAccessor;
        }

        /// <summary>
        /// Gets or sets a comma delimited list of roles that are allowed to access the HTML  block.
        /// </summary>
        [HtmlAttributeName("asp-roles")]
        public string Roles { get; set; }

        public override void Process(TagHelperContext context, TagHelperOutput output)
        {
            var isInRole = false;
            foreach (var role in Roles.Split(',').ToList())
            {
                if (_httpContextAccessor.HttpContext.User.IsInRole(role))
                {
                    isInRole = true;
                    break;
                }
            }
            if (!isInRole)
            {
                output.SuppressOutput();
            }
        }
    }
}
