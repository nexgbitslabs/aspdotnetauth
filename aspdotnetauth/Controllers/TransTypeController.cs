using aspdotnetauth.Models;
using aspdotnetauth.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace aspdotnetauth.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class TransTypeController : ControllerBase
    {
        private readonly ITransTypeService _service;

        //Declare a public controller  passing the interface as a service)
        public TransTypeController(ITransTypeService service)
        {
            _service = service;  //assign the service to a variable called _jservice.
        }

        //Get All transtype records
        [HttpGet]
        public async Task<ActionResult<List<TransTypeDto>>> GetAll()
        {
            var result = await _service.GetAllAsync();
            return Ok(result);
        }

        //Get unique transtype record 
        [HttpGet("{id}")]
        public async Task<ActionResult<TransTypeDto>> GetById(int id)
        {
            var transtype = await _service.GetByIdAsync(id);
            if (transtype == null) return NotFound();
            return Ok(transtype);
        }

        //Create new transtype record
        [HttpPost("bulk")]
        [Authorize]

        public async Task<IActionResult> CreateBulk(List<TransTypeDto> dtos)
        {
            if (dtos == null || dtos.Count == 0)
                return BadRequest("No records provided.");

            // Call bulk create once
            var (inserted, skipped) = await _service.CreateBulkAsync(dtos);

            return Ok(new
            {
                message = $"{inserted.Count} new records inserted, {skipped.Count} already existed.",
                inserted,
                skipped
            });
        }

        //Delete a specific record in transtype entity
        [HttpDelete("{id}")]
        public async Task<IActionResult> Delete(int id)
        {
            var success = await _service.DeleteAsync(id);
            if (!success) return NotFound();
            return NoContent();
        }

        [HttpGet("search")]
        public async Task<IActionResult> Search([FromQuery] string q)
        {
            var results = await _service.SearchAsync(q);

            if (!results.Any())
                return BadRequest(new { error = "Enter at least 2 characters." });

            return Ok(results);
        }
    }
}
