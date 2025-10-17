using System;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using MyStore.Infrastructure.Persistence;

namespace MyStore.WebApi.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    [Authorize]
    public class ReportsController : ControllerBase
    {
        private readonly AppDbContext _db;

        public ReportsController(AppDbContext db)
        {
            _db = db;
        }

        [HttpGet("revenue")]
        public async Task<IActionResult> Revenue([FromQuery] string range = "day")
        {
            var now = DateTime.UtcNow;
            DateTime start = range switch
            {
                "week" => now.Date.AddDays(-7),
                "month" => now.Date.AddMonths(-1),
                _ => now.Date
            };

            var data = await _db.Orders
                .Where(o => o.CreatedAtUtc >= start)
                .GroupBy(o => new { d = o.CreatedAtUtc.Date })
                .Select(g => new { date = g.Key.d, revenue = g.Sum(x => x.TotalAmount) })
                .OrderBy(x => x.date)
                .ToListAsync();

            return Ok(data);
        }

        [HttpGet("top-products")]
        public async Task<IActionResult> TopProducts([FromQuery] int top = 5)
        {
            var data = await _db.OrderItems
                .GroupBy(i => i.ProductId)
                .Select(g => new { productId = g.Key, quantity = g.Sum(x => x.Quantity), revenue = g.Sum(x => x.UnitPrice * x.Quantity) })
                .OrderByDescending(x => x.quantity)
                .Take(top)
                .ToListAsync();
            return Ok(data);
        }

        [HttpGet("inventory")]
        public async Task<IActionResult> Inventory()
        {
            var data = await _db.Products
                .Select(p => new { p.Id, p.Name, p.StockQuantity })
                .OrderBy(p => p.Name)
                .ToListAsync();
            return Ok(data);
        }
    }
}


