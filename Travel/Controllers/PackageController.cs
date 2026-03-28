using Microsoft.AspNetCore.Mvc;
using Travel.Application.Interfaces;
using Travel.Application.Services;
using Travel.Domain.Entities;

namespace Travel.API.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class PackageController : ControllerBase
    {
        private readonly IPackageService _service;

        public PackageController(IPackageService service)
        {
            _service = service;
        }

        [HttpGet]
        public IActionResult GetAll() => Ok(_service.GetAll());

        [HttpGet("{id}")]
        public IActionResult GetById(int id)
        {
            var data = _service.GetById(id);
            return data == null ? NotFound() : Ok(data);
        }

        [HttpPost]
        public IActionResult Create([FromBody] Package package)
        {
            var id = _service.Create(package);
            return Ok(new { id });
        }

        [HttpPut("{id}")]
        public IActionResult Update(int id, [FromBody] Package package)
        {
            package.Id = id;
            return _service.Update(package) ? Ok() : BadRequest();
        }

        [HttpDelete("{id}")]
        public IActionResult Delete(int id)
        {
            return _service.Delete(id) ? Ok() : BadRequest();
        }
    }
}
