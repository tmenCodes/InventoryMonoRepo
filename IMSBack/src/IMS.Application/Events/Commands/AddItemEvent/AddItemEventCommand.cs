using IMS.Domain.Events;
using MediatR;

namespace IMS.Application.Events.Commands
{
    public readonly record struct AddItemEventCommand(Event Event) : IRequest<AddItemEventResponse>;
}
