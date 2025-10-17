using System;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using MyStore.Domain.Entities;
using MyStore.Domain.Enums;

namespace MyStore.Infrastructure.Persistence
{
    public static class DbInitializer
    {
        public static async Task InitializeAsync(IServiceProvider serviceProvider)
        {
            using var scope = serviceProvider.CreateScope();
            var context = scope.ServiceProvider.GetRequiredService<AppDbContext>();

            await context.Database.MigrateAsync();

            // Seed default admin
            var hasAdmin = await context.Users.AnyAsync(u => u.Role == UserRole.Admin);
            if (!hasAdmin)
            {
                var admin = new User
                {
                    Username = "admin",
                    Email = "admin@local",
                    PasswordHash = BCrypt.Net.BCrypt.HashPassword("Admin@123"),
                    Role = UserRole.Admin,
                    IsActive = true
                };
                context.Users.Add(admin);
                await context.SaveChangesAsync();
            }
        }
    }
}


