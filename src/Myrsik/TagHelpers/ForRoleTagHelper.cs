using System.Linq;

using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.AspNetCore.Mvc.ViewFeatures;
using Microsoft.AspNetCore.Razor.TagHelpers;

namespace Myrsik.TagHelpers
{
    [HtmlTargetElement(Attributes = "for-role", TagStructure = TagStructure.WithoutEndTag)]

    public class ForRoleTagHelper : TagHelper
    {
        private const string RoleName = "for-role";

        [HtmlAttributeName(RoleName)]
        public string Roles { get; set; }

        [ViewContext]
        public ViewContext ViewContext { get; set; }

        public override void Process(TagHelperContext context, TagHelperOutput output)
        {
            foreach (var role in Roles.Split(',').ToList())
            {
                if (ViewContext.HttpContext.User.IsInRole(role))
                {
                    TagHelperAttribute test;
                    output.Attributes.TryGetAttribute("hidden", out test);
                    if (test != null)
                    {
                        output.Attributes.Remove(test);
                    }
                    break;
                }
                else
                {
                    output.Attributes.SetAttribute("hidden", null);
                }
            }
        }
    }
}
