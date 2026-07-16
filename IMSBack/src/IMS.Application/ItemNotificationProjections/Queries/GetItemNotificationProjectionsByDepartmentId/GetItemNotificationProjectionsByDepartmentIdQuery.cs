using MediatR;

namespace IMS.Application.ItemNotificationProjections.Queries
{
    public readonly record struct GetItemNotificationProjectionsByDepartmentIdQuery : IRequest<GetItemNotificationProjectionsByDepartmentIdResponse>
    {
        public Guid DepartmentId { get; init; }
        public bool ShouldIncludeInactiveItems { get; init; }

        public GetItemNotificationProjectionsByDepartmentIdQuery(Guid departmentId, bool shouldIncludeInactiveItems)
        {
            DepartmentId = departmentId;
            ShouldIncludeInactiveItems = shouldIncludeInactiveItems;
        }
    }
}
