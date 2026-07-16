using MediatR;

namespace IMS.Application.Items
{
    public readonly record struct GetByIdItemQuery(Guid DepartmentId, Guid ItemId) : IRequest<GetByIdItemResponse>;
}
