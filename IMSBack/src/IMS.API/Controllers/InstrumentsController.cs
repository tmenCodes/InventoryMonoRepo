using IMS.Application.Instruments;
using IMS.Application.Instruments.Queries;
using MediatR;
using Microsoft.AspNetCore.Mvc;

namespace IMS.API.Controllers
{    
    // NOTE - BS - we are disregarding the concept of Instruments for the initial demo.
    //             Revisit integrating Instruments post-release.
    [Route("api/Departments/{departmentId}/[controller]")]
    [NonController]
    public class InstrumentsController : ControllerBase
    {
        private readonly IMediator _mediatr;

        public InstrumentsController(IMediator mediator)
        {
            _mediatr = mediator;
        }

        // GET: api/<InstrumentsController>
        [HttpGet]
        public async Task<IActionResult> Get()
        {
            var request = new GetAllInstrumentsQuery();
            GetAllInstrumentsResponse response;

            try
            {
                response = await _mediatr.Send(request);
            }
            catch (Exception ex)
            {
                return BadRequest("Unable to retrieve all instruments. " + ex.Message);
            }

            return Ok(new { Instruments = response.Instruments });

        }

        [HttpGet("{id}")]
        public async Task<IActionResult> Get(Guid id)
        {
            var request = new GetByIdInstrumentQuery { InstrumentId = id };
            GetByIdInstrumentResponse response;

            try
            {
                response = await _mediatr.Send(request);
            }
            catch (Exception ex)
            {
                return BadRequest($"Unable to retrieve instrument with id: ${id}. ${ex.Message}");
            }

            return Ok(new { Instrument = response.Instrument });

        }

        // POST api/<InstrumentsController>
        [HttpPost]
        public void Post([FromBody] string value)
        {
        }

        // PUT api/<InstrumentsController>/5
        [HttpPut("{id}")]
        public void Put(int id, [FromBody] string value)
        {
        }

        // DELETE api/<InstrumentsController>/5
        [HttpDelete("{id}")]
        public void Delete(int id)
        {
        }
    }
}
