using MediatR;

namespace IMS.Application.Departments.Queries.GetById
{
    public readonly record struct GetByIdDepartmentQuery(Guid Id) : IRequest<GetByIdDepartmentResponse>;
}
