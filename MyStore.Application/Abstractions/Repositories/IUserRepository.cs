using System;
using System.Threading.Tasks;
using MyStore.Domain.Entities;

namespace MyStore.Application.Abstractions.Repositories
{
    public interface IUserRepository
    {
        Task<User?> GetByUsernameAsync(string username);
        Task<User?> GetByIdAsync(Guid id);
        Task AddAsync(User user);
        Task SaveChangesAsync();
    }
}


