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
    public class ProductsController : ControllerBase
    {
        private readonly IProductService _service;

        public ProductsController(IProductService service)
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
            var product = await _service.GetAsync(id);
            return product == null ? NotFound() : Ok(product);
        }

        public record UpsertProduct(string Name, string? Description, decimal Price, string Sizes, string Colors, int StockQuantity, Guid CategoryId, string? ImageUrl);

        [HttpPost]
        [Authorize(Roles = nameof(UserRole.Admin))]
        public async Task<IActionResult> Create([FromBody] UpsertProduct request)
        {
            var entity = new Product
            {
                Name = request.Name,
                Description = request.Description,
                Price = request.Price,
                Sizes = request.Sizes,
                Colors = request.Colors,
                StockQuantity = request.StockQuantity,
                CategoryId = request.CategoryId,
                ImageUrl = request.ImageUrl
            };
            await _service.CreateAsync(entity);
            return CreatedAtAction(nameof(Get), new { id = entity.Id }, entity);
        }

        [HttpPut("{id}")]
        [Authorize(Roles = nameof(UserRole.Admin))]
        public async Task<IActionResult> Update(Guid id, [FromBody] UpsertProduct request)
        {
            var ok = await _service.UpdateAsync(id, e => {
                e.Name = request.Name;
                e.Description = request.Description;
                e.Price = request.Price;
                e.Sizes = request.Sizes;
                e.Colors = request.Colors;
                e.StockQuantity = request.StockQuantity;
                e.CategoryId = request.CategoryId;
                e.ImageUrl = request.ImageUrl;
            });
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


