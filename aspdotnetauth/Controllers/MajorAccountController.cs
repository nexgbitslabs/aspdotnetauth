using aspdotnetauth.Models;
using aspdotnetauth.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace aspdotnetauth.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class MajorAccountController : ControllerBase
    {
        private readonly IMajorAccountService _service;

        //Declare a public controller  passing the interface as a service)
        public MajorAccountController(IMajorAccountService service)
        {
            _service = service;  //assign the service to a variable called _jservice.
        }

        //Get All majoraccount records
        [HttpGet]
        public async Task<ActionResult<List<MajorAccountDto>>> GetAll()
        {
            var result = await _service.GetAllAsync();
            return Ok(result);
        }

        //Get unique majoraccount record 
        [HttpGet("{id}")]
        public async Task<ActionResult<MajorAccountDto>> GetById(int id)
        {
            var getMaccId = await _service.GetByIdAsync(id);
            if (getMaccId == null) return NotFound();
            return Ok(getMaccId);
        }

        //Create new majoraccount record
        [HttpPost("bulk")]
        [Authorize]

        public async Task<IActionResult> CreateBulk(List<MajorAccountDto> dtos)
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

        //Update a specific record in majoraccount entity
        [HttpPut("{id}")]
        public async Task<IActionResult> Update(int id, MajorAccountDto dto)
        {
            if (id != dto.Id) return BadRequest("Id mismatch");

            var updated = await _service.UpdateAsync(id, dto);
            if (updated == null) return NotFound();

            return Ok(updated);
        }

        //Delete a specific record in majoraccount entity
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
