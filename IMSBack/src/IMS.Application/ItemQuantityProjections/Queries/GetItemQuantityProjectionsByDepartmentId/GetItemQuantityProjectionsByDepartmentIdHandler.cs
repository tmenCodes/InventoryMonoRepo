using AutoMapper;
using IMS.Application.Contracts.Persistence;
using IMS.Application.Projections;
using MediatR;

namespace IMS.Application.ItemQuantityProjections.Queries
{
    internal class GetItemQuantityProjectionsByDepartmentIdHandler 
        : IRequestHandler<GetItemQuantityProjectionsByDepartmentIdQuery, GetItemQuantityProjectionsByDepartmentIdResponse>
    {
        IBaseProjectionRepository<ItemQuantityProjection> _projectionRepository;
        IMapper _mapper;
        public GetItemQuantityProjectionsByDepartmentIdHandler(IBaseProjectionRepository<ItemQuantityProjection> projectionRepository, IMapper mapper)
        {
            _projectionRepository = projectionRepository;
            _mapper = mapper;
        }
        public async Task<GetItemQuantityProjectionsByDepartmentIdResponse> Handle(GetItemQuantityProjectionsByDepartmentIdQuery request, CancellationToken cancellationToken)
        {
            List<ItemQuantityProjection> allItemQuantityProjections;
            List<ItemQuantityProjection> activeAndNewItemQuantityProjections;
            List<ItemQuantityProjectionDTO> itemQuantityProjectionDTOs;

            allItemQuantityProjections = await _projectionRepository.GetProjectionsForDepartment(request.DepartmentId);

            if (request.ShouldIncludeInactiveItems)
            {
                itemQuantityProjectionDTOs = _mapper.Map<List<ItemQuantityProjection>, List<ItemQuantityProjectionDTO>>(allItemQuantityProjections);
            }
            else
            {
                activeAndNewItemQuantityProjections = allItemQuantityProjections.Where(i => i.IsDeactive == false).ToList();
                itemQuantityProjectionDTOs = _mapper.Map<List<ItemQuantityProjection>, List<ItemQuantityProjectionDTO>>(activeAndNewItemQuantityProjections);
            }

            return new GetItemQuantityProjectionsByDepartmentIdResponse(itemQuantityProjectionDTOs);
        }
    }
}
