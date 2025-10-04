using aspdotnetauth.Models;
using aspdotnetauth.Services;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace aspdotnetauth.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class GeneralLedgerController : ControllerBase
    {
        private readonly GeneralLedgerService _service;

        public GeneralLedgerController(GeneralLedgerService service)
        {
            _service = service;
        }

        [HttpGet]
        public async Task<ActionResult<List<GeneralLedgerDto>>> GetAll()
        {
            var result = await _service.GetAllAsync();
            return Ok(result);
        }

        [HttpGet("{id}")]
        public async Task<ActionResult<GeneralLedgerDto>> GetById(int id)
        {
            var glid = await _service.GetByIdAsync(id);
            if (glid != null) return NotFound();
            return Ok(glid);
        }

        [HttpPut("{id}")]
        public async Task<IActionResult> Update(int id, GeneralLedgerDto dto)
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
    }
}
