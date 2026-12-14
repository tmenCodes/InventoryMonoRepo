using System.Text.RegularExpressions;

namespace IMS.API.Utilities
{
    public static class HttpUtils
    {
        private const string SCHEME_SEPARATOR = "://";
        public static IServiceProvider Instance { get; set; }
         
        public static string GetCurrentEnv()
        {
            var env = Instance.GetRequiredService<IHostEnvironment>();
            return env.EnvironmentName;
        }
        
        /// <summary>
        /// Builds the absolute URI the client used for this request. Behind nginx, <c>Scheme</c> and
        /// <c>PathBase</c> come from the forwarded headers (see <c>AddForwardedHeaderOptions</c>).
        /// </summary>
        public static Uri GetUri(HttpRequest httpRequest)
        {
            UriBuilder uriBuilder;
            string uri;

            uri = httpRequest.Scheme + SCHEME_SEPARATOR + httpRequest.Host + httpRequest.PathBase + httpRequest.Path;
            uriBuilder = new UriBuilder(uri);

            return uriBuilder.Uri;
        }

        public static Uri GetUriForQRCode(HttpRequest httpRequest)
        {
            const string BARCODE_URL_ROUTE = "Barcode";
            const string EVENT_URL_ROUTE = "Events";

            Uri originalUri;
            string modifiedAbsoluteUri;

            originalUri = GetUri(httpRequest);

            modifiedAbsoluteUri = Regex.Replace(
                originalUri.AbsoluteUri, 
                BARCODE_URL_ROUTE, 
                EVENT_URL_ROUTE, 
                RegexOptions.IgnoreCase);

            return new Uri(modifiedAbsoluteUri);
        }
    }
}
