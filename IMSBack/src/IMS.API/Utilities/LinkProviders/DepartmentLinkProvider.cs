using IMS.API.ViewModels;
using IMS.API.Contracts;

namespace IMS.API.Utilities.LinkProviders
{
    public class DepartmentLinkProvider : LinkProvider
    {
        private const string PATH_ITEMS = "Items";
        private const string PATH_ITEM_QUANTITIES = "ItemQuantities";
        private const string PATH_ITEM_NOTIFICATIONS = "ItemNotifications";
        private const string REL_ITEMS = "items";
        private const string REL_ITEM_QUANTITIES = "itemquantities";
        private const string REL_ITEM_NOTIFICATIONS = "itemnotifications";
        private readonly DepartmentVM _department;
        
        public DepartmentLinkProvider(DepartmentVM department, Uri baseUri) : base(baseUri)
        {
            _department = department;
        }

        public override IList<Link> GetLinks()
        {
            Uri departmentUri;
            Uri baseUriWithTrailingSlash;
            string departmentItemsUri;
            string departmentItemQuantities;
            string departmentItemNotifications;
            string departmentPathWithTrailingSlash;
            List<Link> links;

            if (IsRequestForASingleResource())
            {
                departmentUri = _baseUri;                
            }
            else
            {
                baseUriWithTrailingSlash = new Uri(_baseUri + URL_ROUTE_SEPARATOR);
                departmentUri = new Uri(baseUriWithTrailingSlash, _department.Id.ToString());
            }

            departmentPathWithTrailingSlash = departmentUri.ToString() + URL_ROUTE_SEPARATOR;
            links = new List<Link>();
            
            links.Add(new Link
            {
                Rel = REL_SELF,
                Href = departmentUri.ToString(),
                Method = HTTP_METHOD_GET
            });

            departmentItemsUri = Path.Combine(departmentPathWithTrailingSlash, PATH_ITEMS);
            links.Add(new Link
            {
                Rel = REL_ITEMS,
                Href = departmentItemsUri,
                Method = HTTP_METHOD_GET
            });

            departmentItemQuantities = Path.Combine(departmentPathWithTrailingSlash, PATH_ITEM_QUANTITIES);
            links.Add(new Link
            {
                Rel = REL_ITEM_QUANTITIES,
                Href = departmentItemQuantities,
                Method = HTTP_METHOD_GET
            });

            departmentItemNotifications = Path.Combine(departmentPathWithTrailingSlash, PATH_ITEM_NOTIFICATIONS);
            links.Add(new Link
            {
                Rel = REL_ITEM_NOTIFICATIONS,
                Href = departmentItemNotifications,
                Method = HTTP_METHOD_GET
            });

            return links;
        }
    }
}
