using MediatR;

namespace IMS.Application.Events.Queries.GetAllEventsForItem
{
    public readonly record struct GetAllEventsForItemQuery(Guid DepartmentId, Guid ItemId) : IRequest<GetAllEventsForItemResponse>;
}
