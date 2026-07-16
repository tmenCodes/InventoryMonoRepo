using IMS.Domain.Events;

namespace IMS.Application.Events.Queries
{
    public readonly record struct GetByStreamIdResponse(IReadOnlyList<Event> Events);
}
