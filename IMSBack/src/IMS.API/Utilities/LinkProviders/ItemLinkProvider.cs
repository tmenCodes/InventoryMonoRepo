using IMS.API.ViewModels;
using IMS.API.Contracts;

namespace IMS.API.Utilities.LinkProviders
{
    public class ItemLinkProvider : LinkProvider
    {
        private const string PATH_EVENTS = "Events";
        private const string PATH_BARCODE = "Barcode";
        private const string REL_EVENTS = "events";
        private const string REL_BARCODE = "barcode";
        private readonly ItemVM _item;

        public ItemLinkProvider(ItemVM item, Uri baseUri) : base(baseUri)
        {
            _item = item;
        }

        public override IList<Link> GetLinks()
        {
            Uri itemUri;
            Uri baseUriWithTrailingSlash;
            string itemEventsUri;
            string itemBarcodeUri;
            string itemPathWithTrailingSlash;
            List<Link> links;

            if (IsRequestForASingleResource())
            {
                itemUri = _baseUri;
            }
            else
            {
                baseUriWithTrailingSlash = new Uri(_baseUri + URL_ROUTE_SEPARATOR);
                itemUri = new Uri(baseUriWithTrailingSlash, _item.Id.ToString());
            }

            itemPathWithTrailingSlash = itemUri.ToString() + URL_ROUTE_SEPARATOR;
            links = new List<Link>();

            links.Add(new Link
            {
                Rel = REL_SELF,
                Href = itemUri.ToString(),
                Method = HTTP_METHOD_GET
            });

            itemBarcodeUri = Path.Combine(itemPathWithTrailingSlash, PATH_BARCODE);
            links.Add(new Link
            {
                Rel = REL_BARCODE,
                Href = itemBarcodeUri.ToString(),
                Method = HTTP_METHOD_GET
            });

            itemEventsUri = Path.Combine(itemPathWithTrailingSlash, PATH_EVENTS);
            links.Add(new Link
            {
                Rel = REL_EVENTS,
                Href = itemEventsUri.ToString(),
                Method = HTTP_METHOD_GET
            });

            links.Add(new Link
            {
                Rel = REL_EVENTS,
                Href = itemEventsUri.ToString(),
                Method = HTTP_METHOD_POST
            });

            return links;
        }
    }
}
