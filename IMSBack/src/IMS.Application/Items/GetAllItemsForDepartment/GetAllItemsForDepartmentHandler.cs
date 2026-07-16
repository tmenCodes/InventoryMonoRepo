using AutoMapper;
using IMS.Application.Contracts.Persistence;
using IMS.Application.Exceptions;
using IMS.Domain.Entities;
using MediatR;
using Microsoft.Extensions.Logging;

namespace IMS.Application.Items
{
    internal class GetAllItemsForDepartmentHandler : IRequestHandler<GetAllItemsForDepartmentQuery, GetAllItemsForDepartmentResponse>
    {
        private readonly IBaseCRUDRepository<Department> _repo;
        private readonly IMapper _mapper;
        private readonly ILogger _logger;
        public GetAllItemsForDepartmentHandler(IBaseCRUDRepository<Department> repo, IMapper mapper, ILogger<GetAllItemsForDepartmentHandler> logger)
        {
            _repo = repo;
            _mapper = mapper;
            _logger = logger;
        }
        public async Task<GetAllItemsForDepartmentResponse> Handle(GetAllItemsForDepartmentQuery request, CancellationToken cancellationToken)
        {
            Department department;
            IReadOnlyList<ItemDTO> allDepartmentItemDTOs;
            IReadOnlyList<Item> activeAndNewLotDepartmentItemDTOs;

            try
            {
                department = await _repo.GetByIdAsync(request.DepartmentId);


                if (request.ShouldIncludeInactiveItems)
                {
                    allDepartmentItemDTOs = _mapper.Map<IReadOnlyList<Item>, IReadOnlyList<ItemDTO>>(department.Items);
                }
                else
                {
                
                          var items = department.Items
                        
                                                                  .Where(i => i.LotNumber.IsDeactive == false)
                                                     
                                                                  .ToList();

                          activeAndNewLotDepartmentItemDTOs = items;
                     
                          allDepartmentItemDTOs = _mapper.Map<IReadOnlyList<Item>, IReadOnlyList<ItemDTO>>(activeAndNewLotDepartmentItemDTOs);
                }          
            }
            catch (NullReferenceException)
            {
                throw new DepartmentNotFoundException(request.DepartmentId);
            }

            return new GetAllItemsForDepartmentResponse { Items = allDepartmentItemDTOs };
        }
    }
}
