using System.Linq;
using System.Text;

using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.AspNetCore.Mvc.ViewFeatures;
using Microsoft.AspNetCore.Razor.TagHelpers;
using Myrsik.Data.Interfaces;
using Microsoft.AspNetCore.Mvc.Infrastructure;
using Microsoft.AspNetCore.Mvc.Routing;
using Microsoft.AspNetCore.Mvc;

namespace Myrsik.TagHelpers
{
    [HtmlTargetElement("ul", Attributes = "categories-menu")]
    public class CategoriesMenuTagHelper : TagHelper
    {
        public CategoriesMenuTagHelper(IActionContextAccessor contextAccessor, IUrlHelperFactory urlHelperFactory)
        {
            UrlHelper = urlHelperFactory.GetUrlHelper(contextAccessor.ActionContext);
        }

        public IUrlHelper UrlHelper { get; private set; }

        public object CategoriesMenu { get; set; }
        public string ActionName { get; set; }

        [ViewContext]
        public ViewContext ViewContext { get; set; }

        public override void Process(TagHelperContext context, TagHelperOutput output)
        {
            var content = new StringBuilder();
            output.TagName = "ul";

            var data = CategoriesMenu as ICategoriesViewModel;
            if (data != null)
            {
                foreach (var category in data.Categories)
                {
                    content.AppendFormat(@"<li><a href=""{1}""><svg class=""section-menu_item-icon""><use xlink:href=""#{2}""></use></svg>{0}</a></li>", category.Name, UrlHelper.RouteUrl("category", new { categoryName = category.SeoUrl }), category.Icon);
                }
            }

            output.Content.SetHtmlContent(content.ToString());
        }
    }
}

