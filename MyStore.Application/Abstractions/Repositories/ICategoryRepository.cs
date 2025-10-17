using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using MyStore.Domain.Entities;

namespace MyStore.Application.Abstractions.Repositories
{
    public interface ICategoryRepository
    {
        Task<List<Category>> GetAllAsync();
        Task<Category?> GetByIdAsync(Guid id);
        Task AddAsync(Category category);
        Task SaveChangesAsync();
        void Remove(Category category);
    }
}


