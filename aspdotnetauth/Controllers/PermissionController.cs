using aspdotnetauth.Entities;
using aspdotnetauth.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System;
using System.Threading.Tasks;

namespace aspdotnetauth.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    [Authorize] // Only authenticated users can access
    public class PermissionController : ControllerBase
    {
        private readonly IPermissionService _permissionService;

        public PermissionController(IPermissionService permissionService)
        {
            _permissionService = permissionService;
        }

        // GET: api/Permission
        [HttpGet]
        [Authorize(Policy = "Permissions:Read")]
        public async Task<IActionResult> GetAllPermissions()
        {
            var permissions = await _permissionService.GetAllAsync();
            return Ok(permissions);
        }

        // GET: api/Permission/{id}
        [HttpGet("{id}")]
        [Authorize(Policy = "Permissions:Read")]
        public async Task<IActionResult> GetPermission(int id)
        {
            var permission = await _permissionService.GetByIdAsync(id);
            if (permission == null) return NotFound();
            return Ok(permission);
        }

        // POST: api/Permission
        [HttpPost]
        [Authorize(Policy = "Permissions:Create")]
        public async Task<IActionResult> CreatePermission([FromBody] Permission permission)
        {
            if (!ModelState.IsValid) return BadRequest(ModelState);

            var createdPermission = await _permissionService.CreateAsync(permission);
            return CreatedAtAction(nameof(GetPermission), new { id = createdPermission.Id }, createdPermission);
        }

        // PUT: api/Permission/{id}
        [HttpPut("{id}")]
        [Authorize(Policy = "Permissions:Update")]
        public async Task<IActionResult> UpdatePermission(int id, [FromBody] Permission permission)
        {
            if (permission == null)
                return BadRequest("Request body is required.");

            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            if (id != permission.Id)
                return BadRequest("ID mismatch");

            var updated = await _permissionService.UpdateAsync(permission);
            if (!updated)
                return NotFound();

            return NoContent();
        }


        // DELETE: api/Permission/{id}
        [HttpDelete("{id}")]
        [Authorize(Policy = "Permissions:Delete")]
        public async Task<IActionResult> DeletePermission(int id)
        {
            var deleted = await _permissionService.DeleteAsync(id);
            if (!deleted) return NotFound();

            return NoContent();
        }
    }
}
