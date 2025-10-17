using System;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using MyStore.Application.Abstractions.Repositories;
using MyStore.Domain.Entities;
using MyStore.Infrastructure.Persistence;

namespace MyStore.Infrastructure.Repositories
{
    public class UserRepository : IUserRepository
    {
        private readonly AppDbContext _db;
        public UserRepository(AppDbContext db) { _db = db; }
        public Task AddAsync(User user) => _db.Users.AddAsync(user).AsTask();
        public Task<User?> GetByIdAsync(Guid id) => _db.Users.FirstOrDefaultAsync(u => u.Id == id);
        public Task<User?> GetByUsernameAsync(string username) => _db.Users.FirstOrDefaultAsync(u => u.Username == username);
        public Task SaveChangesAsync() => _db.SaveChangesAsync();
    }
}


