using IMS.Application.Contracts.Persistence;
using IMS.Application.Contracts.Services;
using IMS.Domain.Entities;
using MediatR;
using Microsoft.Extensions.Logging;

namespace IMS.Application.ItemBarcode.Queries
{
    internal class GetItemBarcodeHandler : IRequestHandler<GetItemBarcodeQuery, GetItemBarcodeResponse>
    {
        private readonly IBaseCRUDRepository<Item> _itemRepository;
        private readonly IBarcodeGenerator _barcodeGenerator;
        private readonly ILogger<GetItemBarcodeHandler> _logger;
        public GetItemBarcodeHandler(IBaseCRUDRepository<Item> itemRepository, IBarcodeGenerator barcodeGenerator, ILogger<GetItemBarcodeHandler> logger)
        {
            _itemRepository = itemRepository;
            _barcodeGenerator = barcodeGenerator;
            _logger = logger;
        }
        public async Task<GetItemBarcodeResponse> Handle(GetItemBarcodeQuery request, CancellationToken cancellationToken)
        {
            Item item;
            byte[] barcode;
            string fileName;
          
                item = await _itemRepository.GetByIdAsync(request.itemId);
                //barcode generator does not seem to be working 
                barcode = _barcodeGenerator.GenerateBarcode(request.itemEventsURL, item);
                
                fileName = $"{item.Name.Display} ({item.LotNumber.LotNumber})"; 
                return new GetItemBarcodeResponse(barcode, fileName);
    


        }
    }
}
