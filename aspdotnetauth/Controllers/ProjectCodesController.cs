using aspdotnetauth.Models;
using aspdotnetauth.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace aspdotnetauth.Controllers
{
    [Route("api/[controller]")]
    [Authorize]
    [ApiController]
    public class ProjectCodesController : ControllerBase
    {
        private readonly IProjectCodeService _service;

        public ProjectCodesController(IProjectCodeService service)
        {
            _service = service;
        }

        // GET: api/ProjectCodes
        [HttpGet]
        public async Task<ActionResult<List<ProjectCodesDto>>> GetAll()
        {
            var result = await _service.GetAllAsync();
            return Ok(result);
        }

        // GET: api/ProjectCodes/{id}
        [HttpGet("{id}")]
        public async Task<ActionResult<ProjectCodesDto>> GetById(int id)
        {
            var project = await _service.GetByIdAsync(id);
            if (project == null) return NotFound();
            return Ok(project);
        }

        // POST: api/ProjectCodes
        [HttpPost("bulk")]
        public async Task<IActionResult> CreateBulk(List<ProjectCodesDto> dtos)
{
            if (dtos == null || dtos.Count == 0) return BadRequest();

            foreach (var dto in dtos)
            {
                await _service.CreateAsync(dto);
            }

            return Ok(new { message = "All records inserted successfully" });
        }
        //public async Task<ActionResult<ProjectCodesDto>> Create(ProjectCodesDto dto)
        //{
        //    if (dto == null) return BadRequest();

        //    var created = await _service.CreateAsync(dto);
        //    return CreatedAtAction(nameof(GetById), new { id = created.Id }, created);
        //}

        // PUT: api/ProjectCodes/{id}
        [HttpPut("{id}")]
        public async Task<IActionResult> Update(int id, ProjectCodesDto dto)
        {
            if (id != dto.Id) return BadRequest("ID mismatch");

            var updated = await _service.UpdateAsync(id, dto);
            if (updated == null) return NotFound();

            return NoContent();
        }

        // DELETE: api/ProjectCodes/{id}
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
