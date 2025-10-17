using System;
using System.Linq;
using System.Threading.Tasks;
using MyStore.Domain.Entities;
using MyStore.Domain.Enums;
using MyStore.Application.Services;

namespace MyStore.WebApi.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class CategoriesController : ControllerBase
    {
        private readonly ICategoryService _service;

        public CategoriesController(ICategoryService service)
        {
            _service = service;
        }

        [HttpGet]
        [Authorize]
        public async Task<IActionResult> GetAll()
        {
            return Ok(await _service.GetAllAsync());
        }

        [HttpGet("{id}")]
        [Authorize]
        public async Task<IActionResult> Get(Guid id)
        {
            var category = await _service.GetAsync(id);
            return category == null ? NotFound() : Ok(category);
        }

        public record UpsertCategory(string Name, string? Description);

        [HttpPost]
        [Authorize(Roles = nameof(UserRole.Admin))]
        public async Task<IActionResult> Create([FromBody] UpsertCategory request)
        {
            var entity = await _service.CreateAsync(new Category { Name = request.Name, Description = request.Description });
            return CreatedAtAction(nameof(Get), new { id = entity.Id }, entity);
        }

        [HttpPut("{id}")]
        [Authorize(Roles = nameof(UserRole.Admin))]
        public async Task<IActionResult> Update(Guid id, [FromBody] UpsertCategory request)
        {
            var ok = await _service.UpdateAsync(id, e => { e.Name = request.Name; e.Description = request.Description; });
            if (!ok) return NotFound();
            return NoContent();
        }

        [HttpDelete("{id}")]
        [Authorize(Roles = nameof(UserRole.Admin))]
        public async Task<IActionResult> Delete(Guid id)
        {
            var ok = await _service.DeleteAsync(id);
            if (!ok) return NotFound();
            return NoContent();
        }
    }
}


