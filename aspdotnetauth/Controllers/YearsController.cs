using aspdotnetauth.Models;
using aspdotnetauth.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace aspdotnetauth.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class YearsController : ControllerBase
    {
        private readonly IYearService _service;

        //Declare a public controller  passing the interface as a service)
        public YearsController(IYearService service)
        {
            _service = service;  //assign the service to a variable called _jservice.
        }

        //Get All JobTitles records
        [HttpGet]
        public async Task<ActionResult<List<YearsDto>>> GetAll()
        {
            var result = await _service.GetAllAsync();
            return Ok(result);
        }

        //Get unique JobTitle record 
        [HttpGet("{id}")]
        public async Task<ActionResult<YearsDto>> GetById(int id)
        {
            var jobtitle = await _service.GetByIdAsync(id);
            if (jobtitle == null) return NotFound();
            return Ok(jobtitle);
        }

        //Create new JobTitle record
        [HttpPost("bulk")]
        [Authorize]
        
        public async Task<IActionResult> CreateBulk(List<YearsDto> dtos)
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
        //public async Task<ActionResult<YearsDto>> Create(YearsDto dto)
        //{
        //    if (dto == null) return BadRequest();

        //    var created = await _service.CreateAsync(dto);
        //    return CreatedAtAction(nameof(GetById), new { id = created.Id }, created);
        //}

        //Update a specific record in JobTitle entity
        [HttpPut("{id}")]
        public async Task<IActionResult> Update(int id, YearsDto dto)
        {
            if (id != dto.Id) return BadRequest("Id mismatch");

            var updated = await _service.UpdateAsync(id, dto);
            if (updated == null) return NotFound();

            return Ok(updated);
        }

        //Delete a specific record in JobTitle entity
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
