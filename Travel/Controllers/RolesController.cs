using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Travel.Application.Interfaces;
using Travel.Domain.Entities;

namespace Travel.API.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class RolesController : ControllerBase
    {
        private readonly IRoleService _service;

        public RolesController(IRoleService service)
        {
            _service = service;
        }

        // GET: api/Roles
        [HttpGet]
        public IActionResult Get()
        {
            return Ok(_service.GetAllRoles());
        }

        // POST: api/Roles   (Admin Only)
        [Authorize(Roles = "Admin")]
        [HttpPost]
        public IActionResult Create([FromBody] Role role)
        {
            var id = _service.AddRole(role);
            return Ok(new { id });
        }

        // POST: api/Roles/assign   (Admin Only)
        [Authorize(Roles = "Admin")]
        [HttpPost("assign")]
        public IActionResult Assign([FromBody] AssignRoleDto dto)
        {
            if (dto == null) return BadRequest("Invalid request body");

            var ok = _service.AssignRoleToUser(dto.UserId, dto.RoleId);

            return ok ? Ok("Role assigned successfully") : BadRequest("Failed to assign role");
        }
    }

    // DTO inside same file (allowed)
    public class AssignRoleDto
    {
        public int UserId { get; set; }
        public int RoleId { get; set; }
    }
}
