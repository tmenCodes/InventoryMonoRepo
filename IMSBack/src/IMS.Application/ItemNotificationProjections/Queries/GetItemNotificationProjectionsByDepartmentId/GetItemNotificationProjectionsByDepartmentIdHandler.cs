using AutoMapper;
using IMS.Application.Contracts.Persistence;
using IMS.Application.Projections;
using MediatR;

namespace IMS.Application.ItemNotificationProjections.Queries
{
    internal class GetItemNotificationProjectionsByDepartmentIdHandler :
        IRequestHandler<GetItemNotificationProjectionsByDepartmentIdQuery, GetItemNotificationProjectionsByDepartmentIdResponse>
    {
        IBaseProjectionRepository<ItemNotificationProjection> _projectionRepository;
        private readonly IMapper _mapper;

        public GetItemNotificationProjectionsByDepartmentIdHandler(IBaseProjectionRepository<ItemNotificationProjection> projectionRepository, IMapper mapper)
        {
            _projectionRepository = projectionRepository;
            _mapper = mapper;
        }

        public async Task<GetItemNotificationProjectionsByDepartmentIdResponse> Handle(GetItemNotificationProjectionsByDepartmentIdQuery request, CancellationToken cancellationToken)
        {
            List<ItemNotificationProjection> allItemNotificationProjections;
            List<ItemNotificationProjection> activeAndNewItemNotificationProjections;
            List<ItemNotificationProjectionDTO> itemNotificationProjectionDTOs;

            allItemNotificationProjections = await _projectionRepository.GetProjectionsForDepartment(request.DepartmentId);

            if (request.ShouldIncludeInactiveItems)
            {
                itemNotificationProjectionDTOs = _mapper.Map<List<ItemNotificationProjection>, List<ItemNotificationProjectionDTO>>(allItemNotificationProjections);
            }
            else
            {
                activeAndNewItemNotificationProjections = allItemNotificationProjections.Where(i => i.IsDeactive == false).ToList();
                itemNotificationProjectionDTOs = _mapper.Map<List<ItemNotificationProjection>, List<ItemNotificationProjectionDTO>>(activeAndNewItemNotificationProjections);
            }

            return new GetItemNotificationProjectionsByDepartmentIdResponse(itemNotificationProjectionDTOs);
        }
    }
}
