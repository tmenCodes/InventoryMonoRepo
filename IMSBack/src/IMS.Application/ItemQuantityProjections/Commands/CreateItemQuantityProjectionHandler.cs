using AutoMapper;
using IMS.Application.Contracts.Persistence;
using IMS.Application.Projections;
using MediatR;
using Microsoft.Extensions.Logging;

namespace IMS.Application.ItemQuantityProjections.Commands;

public class CreateItemQuantityProjectionHandler : IRequestHandler<CreateItemQuantityProjectionsCommand, ItemQuantityProjectionDTO>
{

    private readonly IBaseProjectionRepository<ItemQuantityProjection> _projectionRepository;
    private readonly IMapper _mapper; 
    private readonly ILogger<CreateItemQuantityProjectionHandler> _logger;
    
    
    public CreateItemQuantityProjectionHandler(IBaseProjectionRepository<ItemQuantityProjection> projectionRepository, IMapper mapper, ILogger<CreateItemQuantityProjectionHandler> logger)
    {
        _projectionRepository = projectionRepository;
        _mapper = mapper;
        _logger = logger;
    }

    public async Task<ItemQuantityProjectionDTO> Handle(CreateItemQuantityProjectionsCommand request,
        CancellationToken cancellationToken)
    {
        var itemquantity = _mapper.Map<ItemQuantityProjectionDTO, ItemQuantityProjection>(request.ItemQuantityProjectionDto); 
       
        // Type type = itemquantity.GetType();
        // var properties = type.GetProperties();
        //  foreach (var property in properties)
        //  {
        //      try
        //      {
        //          object propertyValue = property.GetValue(itemquantity, null);
        //          Console.WriteLine($"{property.Name}: {propertyValue}");
        //      }
        //      catch (Exception ex)
        //      {
        //           _logger.LogInformation($"{property.Name}: (Could not get value - {ex.Message})");
        //      }
        //  }
       await  _projectionRepository.CreateItemQuantityProjection(itemquantity);
        return request.ItemQuantityProjectionDto;
    }
    
}