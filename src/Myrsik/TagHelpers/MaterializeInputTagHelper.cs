using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.AspNetCore.Mvc.ModelBinding;
using Microsoft.AspNetCore.Mvc.ViewFeatures;
using Microsoft.AspNetCore.Razor.TagHelpers;

namespace Myrsik.TagHelpers
{
    [HtmlTargetElement(Attributes = "validation-for")]
    public class MaterializeInput : TagHelper
    {
        private const string MaterializeInvalidateClass = "validation-class";
        private const string MaterializeValidateForProperty = "validation-for";

        [HtmlAttributeName(MaterializeInvalidateClass)]
        public string MaterializeInvalidateClassName { get; set; }

        [HtmlAttributeName(MaterializeValidateForProperty)]
        public string MaterializeValidateForPropertyName { get; set; }

        [ViewContext]
        public ViewContext ViewContext { get; set; }

        public override void Process(TagHelperContext context, TagHelperOutput output)
        {
            //var childContent = await output.GetChildContentAsync();
            //string content = childContent.GetContent();
            //output.Content.SetHtmlContent(content);
            base.Process(context, output);

            ModelStateEntry validationState;
            ViewContext.ModelState.TryGetValue(MaterializeValidateForPropertyName, out validationState);

            if (validationState != null && validationState.ValidationState == ModelValidationState.Invalid)
            {
                var classValue = string.IsNullOrEmpty(MaterializeInvalidateClassName) ? "invalid" : MaterializeInvalidateClassName;
                if (output.Attributes.ContainsName("class"))
                {
                    classValue = string.Format("{0} {1}", output.Attributes["class"].Value, classValue);
                }

                output.Attributes.SetAttribute("class", classValue);
            }
        }
    }
}
