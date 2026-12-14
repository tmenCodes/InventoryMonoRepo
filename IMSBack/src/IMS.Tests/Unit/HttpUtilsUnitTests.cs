using FluentAssertions;
using IMS.API.Utilities;
using Microsoft.AspNetCore.Http;
using NUnit.Framework;

namespace IMS.Tests.Unit
{
    [TestFixture]
    public class HttpUtilsUnitTests
    {
        private const string LOCAL_HOST = "localhost:7241";
        private const string PROXY_HOST = "localhost";
        private const string PROXY_PREFIX = "/backend";
        private const string DEPARTMENTS_PATH = "/api/Departments";

        private static HttpRequest CreateRequest(string scheme, string host, string pathBase, string path)
        {
            var request = new DefaultHttpContext().Request;
            request.Scheme = scheme;
            request.Host = new HostString(host);
            request.PathBase = new PathString(pathBase);
            request.Path = new PathString(path);
            return request;
        }

        [Test]
        public void GetUri_WithoutPathBase_ReturnsDirectApiUri()
        {
            var request = CreateRequest("https", LOCAL_HOST, string.Empty, DEPARTMENTS_PATH);

            var uri = HttpUtils.GetUri(request);

            uri.AbsoluteUri.Should().Be("https://localhost:7241/api/Departments");
        }

        [Test]
        public void GetUri_BehindProxy_IncludesForwardedSchemeAndPrefix()
        {
            var request = CreateRequest("http", PROXY_HOST, PROXY_PREFIX, DEPARTMENTS_PATH);

            var uri = HttpUtils.GetUri(request);

            uri.AbsoluteUri.Should().Be("http://localhost/backend/api/Departments");
        }

        [Test]
        public void GetUriForQRCode_BehindProxy_KeepsPrefixAndSwapsBarcodeForEvents()
        {
            var request = CreateRequest("http", PROXY_HOST, PROXY_PREFIX, "/api/Departments/1/Items/2/Barcode");

            var uri = HttpUtils.GetUriForQRCode(request);

            uri.AbsoluteUri.Should().Be("http://localhost/backend/api/Departments/1/Items/2/Events");
        }
    }
}
