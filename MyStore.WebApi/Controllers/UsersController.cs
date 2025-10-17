using System;
using System.Linq;
using System.Security.Claims;
using System.Threading.Tasks;
using BCrypt.Net;
using Microsoft.EntityFrameworkCore;
using MyStore.Domain.Enums;
using MyStore.Infrastructure.Persistence;

namespace MyStore.WebApi.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class UsersController : ControllerBase
    {
        private readonly AppDbContext _db;

        public UsersController(AppDbContext db)
        {
            _db = db;
        }

        public record UpdateProfileRequest(string Email, string? Password);
        public record UpdateRoleRequest(UserRole Role);

        [HttpGet("me")]
        [Authorize]
        public async Task<IActionResult> Me()
        {
            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier) ?? User.FindFirstValue(ClaimTypes.Name);
            if (userId == null) return Unauthorized();
            Guid id;
            if (!Guid.TryParse(userId, out id))
            {
                var username = User.Identity?.Name;
                var u = await _db.Users.FirstOrDefaultAsync(x => x.Username == username);
                return u == null ? Unauthorized() : Ok(new { u.Id, u.Username, u.Email, u.Role });
            }
            var user = await _db.Users.FindAsync(id);
            return user == null ? Unauthorized() : Ok(new { user.Id, user.Username, user.Email, user.Role });
        }

        [HttpPut("me")]
        [Authorize]
        public async Task<IActionResult> UpdateProfile([FromBody] UpdateProfileRequest request)
        {
            var username = User.Identity?.Name;
            var user = await _db.Users.FirstOrDefaultAsync(x => x.Username == username);
            if (user == null) return Unauthorized();
            user.Email = request.Email;
            if (!string.IsNullOrWhiteSpace(request.Password))
            {
                user.PasswordHash = BCrypt.Net.BCrypt.HashPassword(request.Password);
            }
            await _db.SaveChangesAsync();
            return NoContent();
        }

        [HttpPut("{id}/role")]
        [Authorize(Roles = nameof(UserRole.Admin))]
        public async Task<IActionResult> UpdateRole(Guid id, [FromBody] UpdateRoleRequest request)
        {
            var user = await _db.Users.FindAsync(id);
            if (user == null) return NotFound();
            user.Role = request.Role;
            await _db.SaveChangesAsync();
            return NoContent();
        }
    }
}


