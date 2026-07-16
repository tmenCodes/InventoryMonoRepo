using MediatR;

namespace IMS.Application.ItemBarcode.Queries
{
    public readonly record struct GetItemBarcodeQuery(string itemEventsURL, Guid itemId) : IRequest<GetItemBarcodeResponse>;
}
