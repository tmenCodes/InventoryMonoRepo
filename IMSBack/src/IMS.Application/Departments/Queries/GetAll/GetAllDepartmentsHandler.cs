using AutoMapper;
using IMS.Application.Contracts.Persistence;
using IMS.Domain.Entities;
using MediatR;

namespace IMS.Application.Departments.Queries
{
    internal class GetAllDepartmentsHandler : IRequestHandler<GetAllDepartmentsQuery, GetAllDepartmentsResponse>
    {
        private readonly IBaseCRUDRepository<Department> _departmentsRepository;
        public GetAllDepartmentsHandler(IBaseCRUDRepository<Department> departmentsRepository)
        {
            _departmentsRepository = departmentsRepository;
        }
        public async Task<GetAllDepartmentsResponse> Handle(GetAllDepartmentsQuery request, CancellationToken cancellationToken)
        {
            IReadOnlyList<Department> departments;
            GetAllDepartmentsResponse response;

            departments = await _departmentsRepository.GetAllAsync();
            response = new GetAllDepartmentsResponse(departments);

            return response;
        }
    }
}
