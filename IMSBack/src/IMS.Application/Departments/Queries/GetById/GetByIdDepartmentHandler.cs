using IMS.Application.Contracts.Persistence;
using IMS.Domain.Entities;
using MediatR;

namespace IMS.Application.Departments.Queries.GetById
{
    internal class GetByIdDepartmentHandler : IRequestHandler<GetByIdDepartmentQuery, GetByIdDepartmentResponse>
    {
        private readonly IBaseCRUDRepository<Department> _departmentsRepository;
        public GetByIdDepartmentHandler(IBaseCRUDRepository<Department> departmentsRepository)
        {
            _departmentsRepository = departmentsRepository;
        }
        public async Task<GetByIdDepartmentResponse> Handle(GetByIdDepartmentQuery request, CancellationToken cancellationToken)
        {
            Department department;
            GetByIdDepartmentResponse response;

            department = await _departmentsRepository.GetByIdAsync(request.Id);
            response = new GetByIdDepartmentResponse(department);

            return response;

        }
    }
}
