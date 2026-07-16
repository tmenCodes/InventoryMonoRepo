using System.Text.RegularExpressions;

namespace IMS.API.Utilities
{
    public static class HttpUtils
    {
        private const string REQUEST_SCHEME = "https";
        private const string SCHEME_SEPARATOR = "://";
        public static IServiceProvider Instance { get; set; }
         
        public static string GetCurrentEnv()
        {
            var env = Instance.GetRequiredService<IHostEnvironment>();
            return env.EnvironmentName;
        }
        
        public static Uri GetUri(HttpRequest httpRequest)
        {
            UriBuilder uriBuilder;
            string uri;
   
            //needed to add /backend for the reverse proxy server to serve these routes- these routes will disable locally
         //   uri = REQUEST_SCHEME + SCHEME_SEPARATOR + httpRequest.Host + "/backend" +  httpRequest.Path;
            uri = REQUEST_SCHEME + SCHEME_SEPARATOR + httpRequest.Host  +  httpRequest.Path;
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
