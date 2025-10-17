using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using MyStore.Domain.Entities;
using MyStore.Domain.Enums;
using MyStore.Application.Services;

namespace MyStore.WebApi.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class OrdersController : ControllerBase
    {
        private readonly IOrderService _service;

        public OrdersController(IOrderService service)
        {
            _service = service;
        }

        public record OrderItemDto(Guid ProductId, string Size, string Color, int Quantity, decimal UnitPrice);
        public record CreateOrderDto(Guid CustomerId, List<OrderItemDto> Items);
        public record UpdateStatusDto(OrderStatus Status);

        [HttpGet]
        [Authorize]
        public async Task<IActionResult> GetAll()
        {
            return Ok((await _service.GetAllAsync()).OrderByDescending(o => o.CreatedAtUtc));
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
        public async Task<IActionResult> Create([FromBody] CreateOrderDto request)
        {
            var order = await _service.CreateAsync(
                request.CustomerId,
                request.Items.Select(i => (i.ProductId, i.Size, i.Color, i.Quantity, i.UnitPrice))
            );
            return CreatedAtAction(nameof(Get), new { id = order.Id }, order);
        }

        [HttpPatch("{id}/status")]
        [Authorize(Roles = nameof(UserRole.Admin) + "," + nameof(UserRole.Staff))]
        public async Task<IActionResult> UpdateStatus(Guid id, [FromBody] UpdateStatusDto request)
        {
            var ok = await _service.UpdateStatusAsync(id, request.Status);
            return ok ? NoContent() : NotFound();
        }
    }
}


