using AutoMapper;
using IMS.API.ViewModels;
using IMS.API.Contracts;
using IMS.API.Utilities.LinkProviders;
using IMS.Application.Departments.Queries;
using IMS.Application.Departments.Queries.GetById;
using IMS.Application.Exceptions;
using IMS.Domain.Entities;
using MediatR;
using Microsoft.AspNetCore.Mvc;
using IMS.API.Utilities;

namespace IMS.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class DepartmentsController : ControllerBase
    {
        private const string INTERNAL_SERVER_ERROR_MESSAGE = "Unable to retrieve department(s). ";
        private readonly IMediator _mediator;
        private readonly IMapper _mapper;
        private readonly ILogger<DepartmentsController> _logger;

        public DepartmentsController(IMediator mediator, IMapper mapper, ILogger<DepartmentsController> logger)
        {
            _mediator = mediator;
            _mapper = mapper;
            _logger = logger;
        }

        /// <summary>
        ///     Retrieve a list of all departments
        /// </summary>
        /// <remarks>
        ///     Each department object returned from this endpoint will only contain the department's display name, technical name and id.
        /// </remarks>
        /// <returns>A list of all departments</returns>
        /// <response code="200">Returns a list of all departments.</response>
        [HttpGet]
        [ProducesResponseType(typeof(DepartmentsVM), StatusCodes.Status200OK)]
        public async Task<IActionResult> Get()
        {
            DepartmentsVM apiResponse;
            IReadOnlyList<DepartmentVM> departmentsVM;
            GetAllDepartmentsQuery applicationRequest;
            GetAllDepartmentsResponse applicationResponse;
            LinkProvider linkProvider;
            Uri departmentUri;


            try
            {
                applicationRequest = new GetAllDepartmentsQuery();
                applicationResponse = await _mediator.Send(applicationRequest);

                departmentsVM = _mapper.Map<IReadOnlyList<Department>, IReadOnlyList<DepartmentVM>>(applicationResponse.Departments);
                apiResponse = new DepartmentsVM(departmentsVM);
                
                //genrating link for each department 
                foreach (DepartmentVM departmentVM in apiResponse.Departments)
                {
                    departmentUri = HttpUtils.GetUri(HttpContext.Request);
      
  
                    linkProvider = LinkProviderFactory.GetLinkProvider(departmentVM, departmentUri);
                    departmentVM.Links = linkProvider.GetLinks();
                }
            }
            catch (Exception ex)
            {
                _logger.LogError(ex.ToString());
                return StatusCode(StatusCodes.Status500InternalServerError,
                                  INTERNAL_SERVER_ERROR_MESSAGE + ex.Message);
            }

            return Ok(apiResponse);
        }

        /// <summary>
        ///     Retrieve a single department by its id
        /// </summary>
        /// <remarks>
        ///     The department object returned from this endpoint will only contain the department's display name, technical name and id.
        /// </remarks>
        /// <param name="departmentid">The id of the department to retrieve.</param>
        /// <returns>A single department object corresponding to the passed in id.</returns>
        /// <response code="200">Returns a single department object corresponding to the passed in id.</response>
        /// <response code="404">There was no department found associated with the given departmentId.</response>
        [HttpGet("{departmentId}")]
        [ProducesResponseType(typeof(DepartmentVM), StatusCodes.Status200OK)]
        [ProducesResponseType(404)]
        public async Task<IActionResult> Get(Guid departmentId)
        {
            DepartmentVM apiResponse;
            GetByIdDepartmentQuery applicationRequest;
            GetByIdDepartmentResponse applicationResponse;
            LinkProvider linkProvider;
            Uri departmentUri;

            try
            {
                applicationRequest = new GetByIdDepartmentQuery(departmentId);
                applicationResponse = await _mediator.Send(applicationRequest);

                apiResponse = _mapper.Map<Department, DepartmentVM>(applicationResponse.Department);

                departmentUri = HttpUtils.GetUri(HttpContext.Request);
                
                linkProvider = LinkProviderFactory.GetLinkProvider(apiResponse, departmentUri);
                apiResponse.Links = linkProvider.GetLinks();
            }
            catch (DepartmentNotFoundException ex)
            {
                return NotFound(ex.Message);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex.ToString());
                return StatusCode(StatusCodes.Status500InternalServerError,
                                  INTERNAL_SERVER_ERROR_MESSAGE + ex.Message);
            }

            return Ok(apiResponse);
        }
    }
}
