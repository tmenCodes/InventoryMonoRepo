using IMS.API.ViewModels;

namespace IMS.API.Contracts
{
    public abstract class LinkProvider
    {
        protected const string HTTP_METHOD_GET = "GET";
        protected const string HTTP_METHOD_POST = "POST";
        protected const string URL_ROUTE_SEPARATOR = "/";
        protected const string REL_SELF = "self";

        protected readonly Uri _baseUri;

        public LinkProvider(Uri baseUri)
        {
            _baseUri = baseUri;
        }

        public abstract IList<Link> GetLinks();
        protected bool IsRequestForASingleResource()
        {
            string lastRouteSegment;

            lastRouteSegment = _baseUri.Segments.Last();
            return Guid.TryParse(lastRouteSegment, out Guid _);
        }
    }
}
