using System;
using System.Linq;
using System.Threading.Tasks;
using MyStore.Domain.Entities;
using MyStore.Domain.Enums;
using MyStore.Application.Services;
using MyStore.Application.Abstractions.Repositories;

namespace MyStore.WebApi.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class CustomersController : ControllerBase
    {
        private readonly ICustomerService _service;
        private readonly IOrderRepository _orders;

        public CustomersController(ICustomerService service, IOrderRepository orders)
        {
            _service = service;
            _orders = orders;
        }

        public record UpsertCustomer(string FullName, string PhoneNumber, string Address);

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
            var entity = await _service.GetAsync(id);
            return entity == null ? NotFound() : Ok(entity);
        }

        [HttpPost]
        [Authorize(Roles = nameof(UserRole.Admin) + "," + nameof(UserRole.Staff))]
        public async Task<IActionResult> Create([FromBody] UpsertCustomer request)
        {
            var entity = await _service.CreateAsync(new Customer { FullName = request.FullName, PhoneNumber = request.PhoneNumber, Address = request.Address });
            return CreatedAtAction(nameof(Get), new { id = entity.Id }, entity);
        }

        [HttpPut("{id}")]
        [Authorize(Roles = nameof(UserRole.Admin) + "," + nameof(UserRole.Staff))]
        public async Task<IActionResult> Update(Guid id, [FromBody] UpsertCustomer request)
        {
            var ok = await _service.UpdateAsync(id, e => { e.FullName = request.FullName; e.PhoneNumber = request.PhoneNumber; e.Address = request.Address; });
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

        [HttpGet("{id}/orders")]
        [Authorize]
        public async Task<IActionResult> GetOrderHistory(Guid id)
        {
            var orders = await _orders.GetAllWithDetailsAsync();
            return Ok(orders.Where(o => o.CustomerId == id).OrderByDescending(o => o.CreatedAtUtc));
        }
    }
}


