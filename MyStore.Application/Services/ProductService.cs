using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using MyStore.Application.Abstractions.Repositories;
using MyStore.Domain.Entities;

namespace MyStore.Application.Services
{
    public interface IProductService
    {
        Task<List<Product>> GetAllAsync();
        Task<Product?> GetAsync(Guid id);
        Task<Product> CreateAsync(Product product);
        Task<bool> UpdateAsync(Guid id, Action<Product> update);
        Task<bool> DeleteAsync(Guid id);
    }

    public class ProductService : IProductService
    {
        private readonly IProductRepository _repo;

        public ProductService(IProductRepository repo)
        {
            _repo = repo;
        }

        public Task<List<Product>> GetAllAsync() => _repo.GetAllAsync();

        public Task<Product?> GetAsync(Guid id) => _repo.GetByIdAsync(id);

        public async Task<Product> CreateAsync(Product product)
        {
            await _repo.AddAsync(product);
            await _repo.SaveChangesAsync();
            return product;
        }

        public async Task<bool> UpdateAsync(Guid id, Action<Product> update)
        {
            var entity = await _repo.GetByIdAsync(id);
            if (entity == null) return false;
            update(entity);
            await _repo.SaveChangesAsync();
            return true;
        }

        public async Task<bool> DeleteAsync(Guid id)
        {
            var entity = await _repo.GetByIdAsync(id);
            if (entity == null) return false;
            _repo.Remove(entity);
            await _repo.SaveChangesAsync();
            return true;
        }
    }
}


