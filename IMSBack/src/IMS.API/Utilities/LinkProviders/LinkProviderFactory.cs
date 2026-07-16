using IMS.API.Contracts;
using IMS.API.ViewModels;

namespace IMS.API.Utilities.LinkProviders
{
    public class LinkProviderFactory
    {
        private const string UNSUPPORTED_VIEW_MODEL = "Unsupported view model. Unable to generate links for object.";
        public static LinkProvider GetLinkProvider<TViewModel>(TViewModel viewModel, Uri baseUri)
        {
            switch(viewModel)
            {
                case DepartmentVM department:
                    return new DepartmentLinkProvider(department, baseUri);
                case ItemVM item:
                    return new ItemLinkProvider(item, baseUri);
                default:
                    throw new ArgumentException(UNSUPPORTED_VIEW_MODEL);
            }
        }
    }
}
