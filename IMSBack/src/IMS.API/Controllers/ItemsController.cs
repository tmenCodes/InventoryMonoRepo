using AutoMapper;
using IMS.API.ViewModels;
using IMS.API.Utilities.LinkProviders;
using IMS.Application.Events.Commands;
using IMS.Application.Events.Queries.GetAllEventsForItem;
using IMS.Application.Exceptions;
using IMS.Application.ItemBarcode.Queries;
using IMS.Application.Items;
using IMS.Domain.Events;
using MediatR;
using Microsoft.AspNetCore.Mvc;
using System.Reflection;
using System.Text.Json;
using IMS.API.Utilities;
using IMS.API.Contracts;
using IMS.Application.Events;
using IMS.Application.ItemNotificationProjections.Queries;
using IMS.Application.Items.CreateItemForDepartment;
using IMS.Application.Items.UpdateItemForDepartment;
using IMS.Domain.Entities;

namespace IMS.API.Controllers
{
    [Route("api/Departments/{departmentId}/[controller]")]
    [ApiController]
    public class ItemsController : ControllerBase
    {
        private const string UNABLE_TO_RETRIEVE_ITEMS = "Unable to retrieve item(s). ";
        private const string UNABLE_TO_RETRIEVE_EVENTS = "Unable to retrieve events for item. ";
        private const string UNABLE_TO_PROCESS_EVENT = "Unable to process event. Try again later.";
        private const string UNABLE_TO_RETRIEVE_ITEM_BARCODE = "Unable to retrieve item barcode. ";
        private const string INCLUDE_INACTIVE_QUERY_PARAM = "IncludeInactive";
        private readonly IMediator _mediatr;
        private readonly IMapper _mapper;
        private readonly ILogger<ItemsController>_logger;
        public ItemsController(IMediator mediator, IMapper mapper, ILogger<ItemsController> logger)
        {
            _mediatr = mediator;
            _mapper = mapper;
            _logger = logger;
        }

        /// <summary>
        ///     Retrieve a list of all new lot and current lot items associated with the given department id.
        /// </summary>
        /// <param name="departmentId"></param>
        /// <param name="shouldIncludeInactiveItems">If true, results will include inactive items.</param>
        /// <returns>A list of all items associated with the given department id.</returns>
        /// <response code="200">
        ///     Returns a list of all new lot and current lot items associated with the given department.
        ///     Note, if the 'shouldIncludeInactiveItems' query param was true, the list will include inactive items.
        /// </response>
        /// <response code="404">There was no department found associated associated with the given departmentId.
        /// </response>
        [HttpGet]
        [ProducesResponseType(typeof(ItemsVM), StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public async Task<IActionResult> GetItemsForDepartment(
            Guid departmentId, 
            [FromQuery(Name = INCLUDE_INACTIVE_QUERY_PARAM)]bool shouldIncludeInactiveItems = false)
        {
            ItemsVM apiResponse;
            IReadOnlyList<ItemVM> itemsVM;
            GetAllItemsForDepartmentQuery applicationRequest;
            GetAllItemsForDepartmentResponse applicationResponse;
            LinkProvider linkProvider;
            Uri itemUri;

            try
            {
                applicationRequest = new GetAllItemsForDepartmentQuery(departmentId, shouldIncludeInactiveItems);
                applicationResponse = await _mediatr.Send(applicationRequest);

                itemsVM = _mapper.Map<IReadOnlyList<ItemDTO>, IReadOnlyList<ItemVM>>(applicationResponse.Items);
                apiResponse = new ItemsVM(itemsVM);

                foreach (ItemVM itemVM in apiResponse.Items)
                {
                    itemUri = HttpUtils.GetUri(HttpContext.Request);
                  
                    linkProvider = LinkProviderFactory.GetLinkProvider(itemVM, itemUri);
                    itemVM.Links = linkProvider.GetLinks();
                }
            }
            catch (DepartmentNotFoundException ex)
            {
                return NotFound(ex.Message);
            }
            catch (Exception ex)
            {
                return StatusCode(StatusCodes.Status500InternalServerError,
                                  UNABLE_TO_RETRIEVE_ITEMS + ex.Message);
            }

            return Ok(apiResponse);

        }
        
        //create the post new ITem 
        //creating the links for the items might be a problem
        [HttpPost("Create")]
        public async Task<IActionResult> CreatNewItem(ItemDTO itemDto, [FromRoute] Guid departmentId)
        {
         
           Item item; 
           CreateItemForDepartmentCommand command;
            try
            { 
                //here in lies the problem 
                command = new CreateItemForDepartmentCommand() { ItemDto = itemDto, DepartmentGuid = departmentId }; 
               item =  await _mediatr.Send(command);
            }
            catch (Exception ex)
            {
               return BadRequest(ex.Message);
            }

            return Ok(item);
        }


        //don't really need the department id, but to keeps things consistent that is okay
        [HttpPut("Update")]
        public async Task<IActionResult> UpdateItem(ItemDTO itemDto)
        {
            UpdateItemForDepartmentCommand request;
       
            try
            {
                request = new UpdateItemForDepartmentCommand() { ItemDto = itemDto };
                var updatedItem = await  _mediatr.Send(request);
                return Ok(updatedItem);
            }
            catch (DepartmentNotFoundException ex)
            {
                return NotFound(ex.Message);
            }

 
        }
        

        /// <summary>
        ///     Retrieve a single item by its id.
        /// </summary>
        /// <param name="departmentId">The parent department's id.</param>
        /// <param name="itemId">The id of the item to retrieve</param>
        /// <returns>A single item object corresponding to the passed in item id.</returns>
        /// <response code="200">Returns a single item object corresponding to the passed in item id.</response>
        /// <response code="404">
        ///     Either no department was found with the given departmentId, or no item was found with the given itemId.
        /// </response>
        [HttpGet("{itemId}")]
        [ProducesResponseType(typeof(ItemDTO), StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public async Task<IActionResult> GetItemById(Guid departmentId, Guid itemId)
        {
            ItemVM apiResponse;
            GetByIdItemQuery applicationRequest;
            GetByIdItemResponse applicationResponse;
            LinkProvider linkProvider;
            Uri itemUri;

            try
            {
                applicationRequest = new GetByIdItemQuery { DepartmentId = departmentId, ItemId = itemId };
                applicationResponse = await _mediatr.Send(applicationRequest);

                apiResponse = _mapper.Map<ItemDTO, ItemVM>(applicationResponse.Item);

                itemUri = HttpUtils.GetUri(HttpContext.Request);
                linkProvider = LinkProviderFactory.GetLinkProvider(apiResponse, itemUri);
                apiResponse.Links = linkProvider.GetLinks();
            }
            catch (DepartmentNotFoundException ex)
            {
                return NotFound(ex.Message);
            }
            catch (ItemNotFoundException ex)
            {
                return NotFound(ex.Message);
            }
            catch (Exception ex)
            {
                return StatusCode(StatusCodes.Status500InternalServerError,
                                  UNABLE_TO_RETRIEVE_ITEMS + ex.Message);
            }

            return Ok(apiResponse);            
        }

        /// <summary>
        /// Retrieve a list of all events for the associated item.
        /// </summary>
        /// <param name="departmentId">The grandparent department's id</param>
        /// <param name="itemId">The parent item's id</param>
        /// <returns>A list of of all events associated with the given item id.</returns>
        /// <response code="200">Returns a list of events associated with the given item.</response>
        /// <response code="404">
        ///     Either no department was found with the given departmentId, or no item was found with the given itemId.
        /// </response>
        [HttpGet("{itemId}/events")]
        [ProducesResponseType(typeof(ItemEventsVM), StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public async Task<IActionResult> GetEventsForItem(Guid departmentId, Guid itemId)
        {
            ItemEventsVM apiResponse;
            GetAllEventsForItemQuery applicationRequest;
            GetAllEventsForItemResponse applicationResponse;
            List<EventVM> eventViewModels;

            try
            {
                applicationRequest = new GetAllEventsForItemQuery { DepartmentId = departmentId, ItemId = itemId };
                applicationResponse = await _mediatr.Send(applicationRequest);
                eventViewModels = _mapper.Map<List<EventDTO>, List<EventVM>>(applicationResponse.Events);
                apiResponse = new ItemEventsVM(eventViewModels);
            }
            catch (DepartmentNotFoundException ex)
            {
                return NotFound(ex.Message);
            }
            catch (ItemNotFoundException ex)
            {
                return NotFound(ex.Message);
            }
            catch (Exception ex)
            {
                return StatusCode(StatusCodes.Status500InternalServerError,
                                  UNABLE_TO_RETRIEVE_EVENTS + ex.Message);
            }
            
            return Ok(apiResponse);
        }

        /// <summary>
        /// Add a new event for an item.
        /// </summary>
        /// <param name="departmentId"></param>
        /// <param name="itemId"></param>
        /// <param name="newEventVM">
        ///     Event.Type has the following possible options:
        ///     * 1 = ItemReceived
        ///     * 2 = ItemUsed
        ///     * 3 = ItemAdjusted
        ///     
        ///     Event.Metadata must be an object. The possible properties include:
        ///     * ItemId (required) = the Guid id of the parent item
        ///     * Quantity (required) = amount of item that is changing in this event
        ///     * Reason (only for ItemAdjusted events) = integer value corresponding to the ItemAdjustedReasons option
        ///     
        ///     Note: if the Event being submitted is of type ItemAdjusted, then the Event.Metadata.Reason property is required.
        ///     This property has the following options:
        ///     * 1 = ItemFound
        ///     * 2 = ItemLostInLab
        ///     * 3 = ItemBrokenInLab
        ///     * 4 = ItemExpired
        ///     * 5 = ManufacturingDefect
        ///     * 6 = ShippingError
        ///     * 7 = ConsistentQAFailures
        /// </param>
        /// <returns></returns>
        /// <response code="201">Valid event was successfully added.</response>
        /// <response code="400">Malformed or invalid event metadata was submitted.</response>
        /// <response code="404">
        ///     Either no department was found with the given departmentId, or no item was found with the given itemId.
        /// </response>
        [HttpPost("{itemId}/events")]
        [ProducesResponseType(StatusCodes.Status201Created)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public async Task<IActionResult> CreateNewEvent(Guid departmentId, Guid itemId, [FromBody] EventFromClientVM newEventVM)
        {            
            AddItemEventCommand request;
            AddItemEventResponse response;
            Event newEvent;

            try
            {
                newEvent = CreateEvent(newEventVM, departmentId);
                request = new AddItemEventCommand(newEvent);
                response = await _mediatr.Send(request);
            }
            catch (ArgumentException ex)
            {
                return BadRequest(ex.Message);
            }
            catch (InvalidCastException ex)
            {
                return BadRequest(ex.Message);
            }
            catch (JsonException ex)
            {
                return BadRequest(ex.Message);
            }
            catch (DepartmentNotFoundException ex)
            {
                return NotFound(ex.Message);
            }
            catch (ItemNotFoundException ex)
            {
                return NotFound(ex.Message);
            }            
            catch (Exception ex)
            {
                return StatusCode(StatusCodes.Status500InternalServerError,
                                  UNABLE_TO_PROCESS_EVENT + ex.Message);
            }

            return CreatedAtRoute(null, null);
        }

        [HttpGet("{itemId}/barcode")]
        public async Task<IActionResult> GetBarcode(Guid departmentId , Guid itemId)
        {
            const string PNG_CONTENT_TYPE = "image/png";
            FileContentResult apiResponse;
            GetItemBarcodeQuery applicationRequest;
            GetItemBarcodeResponse applicationResponse;
            Uri itemUri;

            try
            {
                itemUri = HttpUtils.GetUriForQRCode(HttpContext.Request);
                applicationRequest = new GetItemBarcodeQuery(itemUri.ToString(), itemId);
                applicationResponse = await _mediatr.Send(applicationRequest);
                apiResponse = new FileContentResult(applicationResponse.Barcode, PNG_CONTENT_TYPE);
                    
              //  apiResponse = new FileContentResult(applicationResponse.Barcode, PNG_CONTENT_TYPE);
                apiResponse.FileDownloadName = applicationResponse.fileName;
                _logger.LogCritical(applicationResponse.fileName);
                //need to set the filetype using file??
        return File(applicationResponse.Barcode, "image/png"); 
            }
            catch (DepartmentNotFoundException ex)
            {
                return NotFound(ex.Message);
            }
            catch (ItemNotFoundException ex)
            {
                return NotFound(ex.Message);
            }
            catch (Exception ex)
            {
              
                return StatusCode(StatusCodes.Status500InternalServerError,
                                  UNABLE_TO_RETRIEVE_ITEM_BARCODE + ex.Message);
            }

            //return apiResponse;
        }

        #region Helper Methods
        private Event CreateEvent(EventFromClientVM newEventVM, Guid departmentId)
        {
            const string UNSUPPORTED_EVENT_TYPE = "Unsupported event type provided. Unable to process event.";
            const string INVALID_METADATA = "Incomplete / invalid metadata. Unable to process event.";

            Event newEvent = null;
            JsonDocument serializedMetadata;

            serializedMetadata = JsonSerializer.SerializeToDocument(newEventVM.Metadata);

            switch (newEventVM.Type)
            {
                case EItemEventTypes.ItemReceived:
                    if (IsValidMetadata(serializedMetadata, typeof(ItemReceivedEventMetadata)))
                    {
                        newEvent = new Event(departmentId,
                                             EItemEventTypes.ItemReceived,
                                             serializedMetadata);
                    }
                    break;
                case EItemEventTypes.ItemUsed:
                    if (IsValidMetadata(serializedMetadata, typeof(ItemUsedEventMetadata)))
                    {
                        newEvent = new Event(departmentId,
                                             EItemEventTypes.ItemUsed,
                                             serializedMetadata);
                    }
                    break;
                case EItemEventTypes.ItemAdjusted:
                    if (IsValidMetadata(serializedMetadata, typeof(ItemAdjustedEventMetadata)))
                    {
                        newEvent = new Event(departmentId,
                                             EItemEventTypes.ItemAdjusted,
                                             serializedMetadata);
                    }
                    break;
                default:
                    throw new ArgumentException(UNSUPPORTED_EVENT_TYPE);
            }

            if (newEvent is null)
            {
                throw new InvalidCastException(INVALID_METADATA);
            }

            return newEvent;
        }

        private bool IsValidMetadata(JsonDocument metadata, Type metadataType)
        {
            if (metadataType is null) return false;
            if (metadata.RootElement.ValueKind != JsonValueKind.Object) return false;

            bool isValidMetadata = true;
            BindingFlags flags = BindingFlags.DeclaredOnly | BindingFlags.Public | BindingFlags.Instance;
            PropertyInfo[] properties = metadataType.GetProperties(flags);

            foreach (var property in properties)
            {
                try
                {
                    metadata.RootElement.GetProperty(property.Name);
                }
                catch (KeyNotFoundException)
                {
                    isValidMetadata = false;
                    break;
                }
            }

            return isValidMetadata &&
                   metadata.RootElement.EnumerateObject().Count() == properties.Count();
        }
        #endregion HelperMethods
    }
}
