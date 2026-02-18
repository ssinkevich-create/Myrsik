using System.Linq;

using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.AspNetCore.Mvc.ModelBinding;
using Microsoft.AspNetCore.Mvc.ViewFeatures;
using Microsoft.AspNetCore.Razor.TagHelpers;

namespace Myrsik.TagHelpers
{
    [HtmlTargetElement("span", Attributes = ErrorMessageForProperty)]
    public class MaterializeLableTagHelper : TagHelper
    {
        private const string ErrorMessageForProperty = "error-message-for";

        [HtmlAttributeName(ErrorMessageForProperty)]
        public string ErrorMessageValue { get; set; }

        [ViewContext]
        public ViewContext ViewContext { get; set; }

        public override async void Process(TagHelperContext context, TagHelperOutput output)
        {
            var childContent = await output.GetChildContentAsync();
            string content = childContent.GetContent();
            output.TagName = "span";
            output.Content.SetHtmlContent(content);

            ModelStateEntry validationState;
            ViewContext.ModelState.TryGetValue(ErrorMessageValue, out validationState);

            if (validationState != null && validationState.ValidationState == ModelValidationState.Invalid)
            {
                output.Content.Append(validationState.Errors.FirstOrDefault().ErrorMessage);
            }
        }
    }
}
