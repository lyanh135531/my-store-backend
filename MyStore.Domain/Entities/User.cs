using System;
using MyStore.Domain.Enums;

namespace MyStore.Domain.Entities
{
    public class User : BaseEntity
    {
        public string Username { get; set; } = string.Empty;
        public string Email { get; set; } = string.Empty;
        public string PasswordHash { get; set; } = string.Empty;
        public UserRole Role { get; set; } = UserRole.Staff;

        public bool IsActive { get; set; } = true;
        public DateTime? LastLoginAtUtc { get; set; }
    }
}


