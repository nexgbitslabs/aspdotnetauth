using aspdotnetauth.Data;
using aspdotnetauth.Models;
using aspdotnetauth.Services;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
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

        [HttpGet("search")]
        public async Task<IActionResult> Search([FromQuery] string q)
        {
            var results = await _service.SearchAsync(q);

            if (!results.Any())
                return BadRequest(new { error = "Enter at least 2 characters." });

            return Ok(results);
        }

        [HttpPost("{userId}/upload-profile-img")]
        public async Task<IActionResult> UploadProfileImg(Guid userId, IFormFile file)
        {
            try
            {
                var profileImgPath = await _service.UploadProfileImageAsync(userId, file);
                return Ok(new { ProfileImg = profileImgPath });
            }
            catch (ArgumentException ex)
            {
                return BadRequest(ex.Message);
            }
            catch (InvalidOperationException ex)
            {
                return NotFound(ex.Message);
            }
            catch (Exception ex)
            {
                return StatusCode(500, $"Unexpected error: {ex.Message}");
            }
        }



    }
}
