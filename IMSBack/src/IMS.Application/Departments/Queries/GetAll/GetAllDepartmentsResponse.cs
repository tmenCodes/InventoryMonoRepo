using IMS.Domain.Entities;

namespace IMS.Application.Departments.Queries
{
    public readonly record struct GetAllDepartmentsResponse(IReadOnlyList<Department> Departments);
}
