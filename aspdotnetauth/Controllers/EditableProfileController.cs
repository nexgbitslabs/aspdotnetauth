using aspdotnetauth.Data;
using aspdotnetauth.Models;
using aspdotnetauth.Services;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore.Migrations.Operations;

namespace aspdotnetauth.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class EditableProfileController : ControllerBase
    {
        private readonly EditableProfileService _service;

        public EditableProfileController(EditableProfileService pservice)
        {
            _service = pservice;
        }

        [HttpGet]
        public async Task<ActionResult<List<EditableProfileRetrieveDto>>> GetAll()
        {
            var result = await _service.GetAllAsync();
            return Ok(result);
        }

        [HttpGet("{id}")]
        public async Task<ActionResult<EditableProfileRetrieveDto>> GetById(int id)
        {
            var prof = await _service.GetByIdAsync(id);
            if(prof != null) return NotFound();
            return Ok(prof);
        }

        [HttpPut("{id}")]
        public async Task<IActionResult> Update(int id, EditableProfileAddDto dto)
        {
            if (id != dto.Id) return NotFound();
            
            var updated = await _service.UpdateAsync(id, dto);
            if(updated == null) return NotFound();

            return NoContent();
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> Delete(int id)
        {
            var success = await _service.DeleteAsync(id);
            if(!success) return NotFound();

            return NoContent();
        }
    }
}
