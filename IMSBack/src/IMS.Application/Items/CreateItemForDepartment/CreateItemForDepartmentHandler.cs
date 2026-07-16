using AutoMapper;
using IMS.Application.Contracts.Persistence;
using IMS.Application.Projections;
using IMS.Domain.Entities;
using MediatR;
using Microsoft.AspNetCore.Http.Metadata;
using Microsoft.Extensions.Logging;

namespace IMS.Application.Items.CreateItemForDepartment;

public class CreateItemForDepartmentHandler : IRequestHandler<CreateItemForDepartmentCommand, Item>
{

    private readonly IBaseCRUDRepository<Item> _repo;
    private readonly IBaseCRUDRepository<Department> _departmentRepo;
    private readonly IBaseProjectionRepository<ItemQuantityProjection> _projectionRepo;
    private readonly IMapper _mapper;
    private readonly ILogger<CreateItemForDepartmentHandler> _logger;
    
    
    public CreateItemForDepartmentHandler(IBaseCRUDRepository<Item> repo, IMapper mapper, 
        ILogger<CreateItemForDepartmentHandler> logger, IBaseCRUDRepository<Department> departmentRepo
        , IBaseProjectionRepository<ItemQuantityProjection> projectionRepo)
    {
        _repo = repo;
        _mapper = mapper;
        _logger = logger;
        _departmentRepo = departmentRepo;
        _projectionRepo = projectionRepo;
    }

    public Task<Item> Handle(CreateItemForDepartmentCommand request, CancellationToken cancellationToken)
    {
        Item item  = _mapper.Map<ItemDTO, Item>(request.ItemDto);
        
        Department department = _departmentRepo.GetByIdAsync(request.DepartmentGuid).Result;
        //item id is set in the automapper
        item.Department = department;
        item.DepartmentId = request.DepartmentGuid;
 
        _logger.LogCritical("--------------------------------------------------");
        _logger.LogCritical(item.ExpirationDate.ToString());
        
    //    ItemQuantityProjection itemQuantityProjection = _mapper.Map<ItemDTO, ItemQuantityProjection>(request.ItemDto);

        
        //itemQuantityProjection.ItemId = item.Id;
       // itemQuantityProjection.DepartmentId = department.Id;
       
       Type type = department.GetType();
        var properties = type.GetProperties();
         foreach (var property in properties)
         {
             try
             {
                 object propertyValue = property.GetValue(department, null);
                _logger.LogCritical($"{property.Name}: {propertyValue}");
             }
             catch (Exception ex)
             {
                  _logger.LogInformation($"{property.Name}: (Could not get value - {ex.Message})");
             }
         }
        
        var item1  =   _repo.AddAsync(item);
        
//how get task out of a value???
        
      //  _projectionRepo.CreateItemQuantityProjection(itemQuantityProjection);

      return item1;
    }
}