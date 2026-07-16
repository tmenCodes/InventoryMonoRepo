using AutoMapper;
using IMS.Application.Contracts.Persistence;
using IMS.Application.Projections;
using IMS.Domain.Entities;
using IMS.Domain.ValueObjects;
using MediatR;
using Microsoft.Extensions.Logging;

namespace IMS.Application.Items.UpdateItemForDepartment;

public class UpdateItemForDepartmentHandler : IRequestHandler<UpdateItemForDepartmentCommand, Item>
{
    private readonly IBaseCRUDRepository<Item> _itemRepository;
    private readonly IBaseProjectionRepository<ItemQuantityProjection> _projectionRepository;
    private readonly ILogger<UpdateItemForDepartmentHandler> _logger;
    private readonly IMapper _mapper;
    
    public UpdateItemForDepartmentHandler(IBaseCRUDRepository<Item> itemRepository, ILogger<UpdateItemForDepartmentHandler> logger
    , IMapper mapper, IBaseProjectionRepository<ItemQuantityProjection> projectionRepository)
    {
        _itemRepository = itemRepository;
        _logger = logger;
        _mapper = mapper;
        _projectionRepository = projectionRepository;
    }
    
    public async Task<Item> Handle(UpdateItemForDepartmentCommand request, CancellationToken cancellationToken)
    {
     
        var item = _mapper.Map<ItemDTO, Item>(request.ItemDto);
        var update =  await  _itemRepository.UpdateAsync(item);
        return update; 
     

        
    }
}