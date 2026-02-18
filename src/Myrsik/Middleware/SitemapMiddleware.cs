using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Infrastructure;
using Microsoft.AspNetCore.Mvc.Routing;
using Myrsik.Data.Interfaces;
using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Myrsik.Middleware
{
    public class SitemapMiddleware
    {
        private readonly RequestDelegate _next;
        
        public IUrlHelper UrlHelper { get; private set; }

        private readonly String rootUrl = "https://myrzik.by";

        public SitemapMiddleware(RequestDelegate next)
        {
            _next = next;
        }

        public async Task Invoke(HttpContext httpContext)
        {
            if (httpContext.Request.Path.Value.Equals("/sitemap.xml", StringComparison.OrdinalIgnoreCase))
            {
                var stream = httpContext.Response.Body;
                httpContext.Response.StatusCode = 200;
                httpContext.Response.ContentType = "application/xml";
                httpContext.Response.Headers.Add("Cache-Control", "no-cache, no-store");
                httpContext.Response.Headers.Add("Expires", "-1");

                var sitemapContent = new StringBuilder("<urlset xmlns=\"http://www.sitemaps.org/schemas/sitemap/0.9\">");
                 
                sitemapContent.AppendLine(AddNode(rootUrl, "", DateTime.Now, 0.9, "monthly"));
                //sitemapContent.AppendLine(AddNode(rootUrl, "Search", DateTime.Now, 0.4, "monthly"));
                sitemapContent.AppendLine(AddNode(rootUrl, "Contacts", DateTime.Now, 0.9, "monthly"));
                sitemapContent.AppendLine(AddNode(rootUrl, "Rules", DateTime.Now, 0.4, "monthly"));

                var _categoryRepository = httpContext.RequestServices.GetService(typeof(ICategoryRepository)) as ICategoryRepository;
                var _productRepository = httpContext.RequestServices.GetService(typeof(IProductRepository)) as IProductRepository;

                var categories = _categoryRepository.GetAll().Where(x => !x.IsDeleted).OrderBy(x => x.Name).ToList();
                foreach (var category in categories)
                {
                    sitemapContent.AppendLine(AddNode(rootUrl, String.Format("{0}", category.SeoUrl), category.UpdatedDate, 0.8));
                }

                var products = _productRepository.AllGroupedIncluding(prop => prop.Category).ToList();
                foreach (var product in products)
                {
                    sitemapContent.AppendLine(AddNode(rootUrl, String.Format("{0}/{1}", product.Category.SeoUrl,  product.SeoUrl), product.UpdatedDate, 0.5, "monthly"));
                }

                sitemapContent.Append("</urlset>");

                using (var memoryStream = new MemoryStream())
                {
                    var bytes = Encoding.UTF8.GetBytes(sitemapContent.ToString());
                    memoryStream.Write(bytes, 0, bytes.Length); memoryStream.Seek(0, SeekOrigin.Begin);
                    await memoryStream.CopyToAsync(stream, bytes.Length);
                }

                return;
            }
            
            await _next(httpContext);
        }

        private string AddNode(string rootUrl, string path, DateTime date, double priority = 0.5, string changefreq = "weekly")
        {
            var node = "";
            node += "<url>";
            node += string.Format("<loc>{0}/{1}</loc>", rootUrl, path.ToLowerInvariant());
            node += string.Format("<lastmod>{0}</lastmod>", date.ToString("yyyy-MM-dd"));
            node += string.Format("<priority>{0}</priority>", priority.ToString(CultureInfo.InvariantCulture));
            node += string.Format("<changefreq>{0}</changefreq>", changefreq);
            node += "</url>";

            return node;
        }

    }

    public static class SecurityMiddlewareExtensions
    {
        public static IApplicationBuilder UseSitemapMiddleware(this IApplicationBuilder builder)
        {
            return builder.UseMiddleware<SitemapMiddleware>();
        }
    }
}
