using aspdotnetauth.Models;
using aspdotnetauth.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace aspdotnetauth.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class MainMenuController : ControllerBase
    {
        private readonly IMainMenuService _service;

        //Declare a public controller  passing the interface as a service)
        public MainMenuController(IMainMenuService service)
        {
            _service = service;  //assign the service to a variable called _jservice.
        }

        //Get All transtype records
        [HttpGet]
        public async Task<ActionResult<List<MainMenuDto>>> GetAll()
        {
            var result = await _service.GetAllAsync();
            return Ok(result);
        }

        //Get unique transtype record 
        [HttpGet("{id}")]
        public async Task<ActionResult<MainMenuDto>> GetById(int id)
        {
            var mmenu = await _service.GetByIdAsync(id);
            if (mmenu == null) return NotFound();
            return Ok(mmenu);
        }

        //Create new transtype record
        [HttpPost("bulk")]
        [Authorize]

        public async Task<IActionResult> CreateBulk(List<MainMenuDto> dtos)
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

        //Update a specific record in transtype entity
        [HttpPut("{id}")]
        public async Task<IActionResult> Update(int id, MainMenuDto dto)
        {
            if (id != dto.Id) return BadRequest("Id mismatch");

            var updated = await _service.UpdateAsync(id, dto);
            if (updated == null) return NotFound();

            return Ok(updated);
        }

        //Delete a specific record in transtype entity
        [HttpDelete("{id}")]
        public async Task<IActionResult> Delete(int id)
        {
            var success = await _service.DeleteAsync(id);
            if (!success) return NotFound();
            return NoContent();
        }
    }
}
