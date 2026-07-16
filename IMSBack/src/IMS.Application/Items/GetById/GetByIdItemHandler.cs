using AutoMapper;
using IMS.Application.Contracts.Persistence;
using IMS.Application.Exceptions;
using IMS.Domain.Entities;
using MediatR;

namespace IMS.Application.Items.GetById
{
    internal class GetByIdItemHandler : IRequestHandler<GetByIdItemQuery, GetByIdItemResponse>
    {
        private readonly IBaseCRUDRepository<Department> _repo;
        private readonly IMapper _mapper;
        public GetByIdItemHandler(IBaseCRUDRepository<Department> repo, IMapper mapper)
        {
            _repo = repo;
            _mapper = mapper;
        }

        public async Task<GetByIdItemResponse> Handle(GetByIdItemQuery request, CancellationToken cancellationToken)
        {
            Department department;
            Item departmentItem;
            ItemDTO departmentItemDTO;

            try
            {
                department = await _repo.GetByIdAsync(request.DepartmentId);
                departmentItem = department.Items.First(i => i.Id == request.ItemId);
                departmentItemDTO = _mapper.Map<ItemDTO>(departmentItem);
                return new GetByIdItemResponse { Item = departmentItemDTO };
            }
            catch (InvalidOperationException)
            {
                throw new ItemNotFoundException(request.ItemId);
            }
        }
    }
}
