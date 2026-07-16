using MediatR;

namespace IMS.Application.ItemQuantityProjections.Queries
{
    public readonly record struct GetItemQuantityProjectionsByDepartmentIdQuery(Guid DepartmentId, bool ShouldIncludeInactiveItems) : IRequest<GetItemQuantityProjectionsByDepartmentIdResponse>;
}
