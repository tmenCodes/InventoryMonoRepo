using MediatR;

namespace IMS.Application.Departments.Queries
{
    public readonly record struct GetAllDepartmentsQuery : IRequest<GetAllDepartmentsResponse>;

}
