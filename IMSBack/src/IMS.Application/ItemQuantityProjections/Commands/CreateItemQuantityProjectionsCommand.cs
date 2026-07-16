

using IMS.Application.Projections;
using MediatR;

namespace IMS.Application.ItemQuantityProjections.Commands
{

    public readonly struct CreateItemQuantityProjectionsCommand :  IRequest<ItemQuantityProjectionDTO>
    {
        public ItemQuantityProjectionDTO ItemQuantityProjectionDto { get; init;  }

        public CreateItemQuantityProjectionsCommand(ItemQuantityProjectionDTO itemQuantityProjectionDto)
        {
            ItemQuantityProjectionDto = itemQuantityProjectionDto;
        }
    }

}