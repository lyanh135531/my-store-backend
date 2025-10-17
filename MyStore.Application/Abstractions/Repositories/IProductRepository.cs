using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using MyStore.Domain.Entities;

namespace MyStore.Application.Abstractions.Repositories
{
    public interface IProductRepository
    {
        Task<List<Product>> GetAllAsync();
        Task<Product?> GetByIdAsync(Guid id);
        Task AddAsync(Product product);
        Task SaveChangesAsync();
        void Remove(Product product);
    }
}


