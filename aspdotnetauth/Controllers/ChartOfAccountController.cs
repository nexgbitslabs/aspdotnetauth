using aspdotnetauth.Models;
using aspdotnetauth.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace aspdotnetauth.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class ChartOfAccountController : ControllerBase
    {
        private readonly IChartOfAccountService _service;

        public ChartOfAccountController(IChartOfAccountService service)
        {
            _service = service;
        }

        [HttpGet]
        public async Task<ActionResult<List<ChartofAccountDto>>> GetAll()
        {
            var result = await _service.GetAllAsync();
            return Ok(result);
        }

        [HttpGet("{id}")]
        public async Task<ActionResult<ChartofAccountDto>> GetById(int id)
        {
            var prof = await _service.GetByIdAsync(id);
            if (prof != null) return NotFound();
            return Ok(prof);
        }

        //Create new majoraccount record
        [HttpPost("bulk")]
        [Authorize]

        public async Task<IActionResult> CreateBulk(List<ChartOfAccountAddDto> dtos)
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

        [HttpPut("{id}")]
        public async Task<IActionResult> Update(int id, ChartOfAccountAddDto dto)
        {
            if (id != dto.Id) return NotFound();

            var updated = await _service.UpdateAsync(id, dto);
            if (updated == null) return NotFound();

            return NoContent();
        }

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
