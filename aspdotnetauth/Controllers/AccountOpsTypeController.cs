using aspdotnetauth.Models;
using aspdotnetauth.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace aspdotnetauth.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class AccountOpsTypeController : ControllerBase
    {
        private readonly IAccountOpsTypeService _service;

        //Declare a public controller  passing the interface as a service)
        public AccountOpsTypeController(IAccountOpsTypeService service)
        {
            _service = service;  //assign the service to a variable called _jservice.
        }

        //Get All JobTitles records
        [HttpGet]
        public async Task<ActionResult<List<AccountOpsTypeDto>>> GetAll()
        {
            var result = await _service.GetAllAsync();
            return Ok(result);
        }

        //Get unique JobTitle record 
        [HttpGet("{id}")]
        public async Task<ActionResult<AccountOpsTypeDto>> GetById(int id)
        {
            var jobtitle = await _service.GetByIdAsync(id);
            if (jobtitle == null) return NotFound();
            return Ok(jobtitle);
        }

        //Create new JobTitle record
        [HttpPost]
        [Authorize]
        public async Task<ActionResult<AccountOpsTypeDto>> Create(AccountOpsTypeDto dto)
        {
            if (dto == null) return BadRequest();

            var created = await _service.CreateAsync(dto);
            return CreatedAtAction(nameof(GetById), new { id = created.Id }, created);
        }

        //Update a specific record in JobTitle entity
        [HttpPut("{id}")]
        public async Task<IActionResult> Update(int id, AccountOpsTypeDto dto)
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
    }
}
