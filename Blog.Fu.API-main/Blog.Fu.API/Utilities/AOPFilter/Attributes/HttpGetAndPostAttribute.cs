using Microsoft.AspNetCore.Mvc.Routing;

namespace Blog.Fu.API.Utilities.AOPFilter.Attributes
{
    internal class HttpGetAndPostAttribute : HttpMethodAttribute
    {
        private static readonly IEnumerable<string> _supportedMethods = ["GET", "POST"];

        /// <summary>
        /// Creates a new <see cref="HttpGetAttribute"/>.
        /// </summary>
        public HttpGetAndPostAttribute()
            : base(_supportedMethods)
        {
        }
    }
}
