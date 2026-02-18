using System.Linq;

using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.AspNetCore.Mvc.ViewFeatures;
using Microsoft.AspNetCore.Razor.TagHelpers;

namespace Myrsik.TagHelpers
{
    [HtmlTargetElement("li", Attributes = "controller-name, action-name", ParentTag = "ul")]
    public class NavLinkTagHelper : TagHelper
    {
        public string ControllerName { get; set; }
        public string ActionName { get; set; }

        [ViewContext]
        public ViewContext ViewContext { get; set; }

        public async override void Process(TagHelperContext context, TagHelperOutput output)
        {
            var childContent = await output.GetChildContentAsync();
            string content = childContent.GetContent();
            output.TagName = "li";
            output.Content.SetHtmlContent(content);

            if (ShouldBeActive())
            {
                MakeActive(output);
            }
        }

        private bool ShouldBeActive()
        {
            string currentController = ViewContext.RouteData.Values["Controller"].ToString();
            string currentAction = ViewContext.RouteData.Values["Action"].ToString();
            bool res;
            if (!string.IsNullOrWhiteSpace(ControllerName) && !string.IsNullOrWhiteSpace(ActionName))
                res = ControllerName.ToLower() == currentController.ToLower() && ActionName.ToLower() == currentAction.ToLower();
            else if (!string.IsNullOrWhiteSpace(ActionName))
                res = ActionName.ToLower() == currentAction.ToLower();
            else if (!string.IsNullOrWhiteSpace(ControllerName))
                res = ControllerName.ToLower() == currentController.ToLower();
            else
                res = false;
            return res;
        }

        private void MakeActive(TagHelperOutput output)
        {
            var classAttr = output.Attributes.FirstOrDefault(a => a.Name == "class");
            if (classAttr == null)
            {
                classAttr = new TagHelperAttribute("class", "active");
                output.Attributes.Add(classAttr);
            }
            else if (classAttr.Value == null || classAttr.Value.ToString().IndexOf("active") < 0)
            {
                output.Attributes.SetAttribute("class", classAttr.Value == null
                    ? "active"
                    : classAttr.Value.ToString() + " active");
            }
        }
    }
}
