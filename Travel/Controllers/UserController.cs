using Microsoft.AspNetCore.Mvc;
using Travel.Application.Interfaces;
using Travel.Domain.Entities;

namespace Travel.API.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class UserController : ControllerBase
    {
        private readonly IUserService _service;

        public UserController(IUserService service)
        {
            _service = service;
        }

        // GET: api/user
        [HttpGet]
        public IActionResult GetAll()
        {
            var users = _service.GetAllUser();
            return Ok(users);
        }

        // GET: api/user/5
        [HttpGet("{id}")]
        public IActionResult GetById(int id)
        {
            var user = _service.GetUserById(id);

            if (user == null)
                return NotFound(new { message = "User not found" });

            return Ok(user);
        }

        // POST: api/user
        [HttpPost]
        public IActionResult Create([FromBody] User user)
        {
            var result = _service.AddUser(user);
            return result ? Ok("User created successfully") : BadRequest("Failed to create user");
        }

        // PUT: api/user/5
        [HttpPut("{id}")]
        public IActionResult Update(int id, [FromBody] User user)
        {
            user.Id = id;
            var result = _service.UpdateUser(user);

            return result ? Ok("User updated successfully") : BadRequest("Failed to update user");
        }

        // DELETE: api/user/5
        [HttpDelete("{id}")]
        public IActionResult Delete(int id)
        {
            var result = _service.DeleteUserById(id);

            return result ? Ok("User deleted successfully") : NotFound("User not found");
        }
    }
}
