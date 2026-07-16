using MediatR;

namespace IMS.Application.Items
{
    public readonly record struct GetAllItemsForDepartmentQuery(Guid DepartmentId, bool ShouldIncludeInactiveItems) : IRequest<GetAllItemsForDepartmentResponse>;
}
