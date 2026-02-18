using System;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Http.Features;

namespace Myrsik.Extensions
{
    public static class HttpExtensions
    {
        /// <summary>
        /// Determines whether the specified HTTP request is an AJAX request.
        /// </summary>
        /// 
        /// <returns>
        /// true if the specified HTTP request is an AJAX request; otherwise, false.
        /// </returns>
        /// <param name="request">The HTTP request.</param><exception cref="T:System.ArgumentNullException">The <paramref name="request"/> parameter is null (Nothing in Visual Basic).</exception>
        public static bool IsAjaxRequest(this HttpRequest request)
        {
            if (request == null)
                throw new ArgumentNullException("request");

            if (request.Headers != null)
                return request.Headers["X-Requested-With"] == "XMLHttpRequest";
            return false;
        }


        /// <summary>
        /// Gets the raw target of an HTTP request.
        /// </summary>
        /// <returns>Raw target of an HTTP request</returns>
        /// <remarks>
        /// ASP.NET Core manipulates the HTTP request parameters exposed to pipeline
        /// components via the HttpRequest class. This extension method delivers an untainted
        /// request target. https://tools.ietf.org/html/rfc7230#section-5.3
        /// </remarks>
        public static string GetRawTarget(this HttpRequest request)
        {
            var httpRequestFeature = request.HttpContext.Features.Get<IHttpRequestFeature>();
            return httpRequestFeature.RawTarget;
        }
    }
}
