using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using MyStore.Application.Abstractions.Repositories;
using MyStore.Domain.Entities;

namespace MyStore.Application.Services
{
    public interface ICategoryService
    {
        Task<List<Category>> GetAllAsync();
        Task<Category?> GetAsync(Guid id);
        Task<Category> CreateAsync(Category category);
        Task<bool> UpdateAsync(Guid id, Action<Category> update);
        Task<bool> DeleteAsync(Guid id);
    }

    public class CategoryService : ICategoryService
    {
        private readonly ICategoryRepository _repo;
        public CategoryService(ICategoryRepository repo) { _repo = repo; }
        public Task<List<Category>> GetAllAsync() => _repo.GetAllAsync();
        public Task<Category?> GetAsync(Guid id) => _repo.GetByIdAsync(id);
        public async Task<Category> CreateAsync(Category category) { await _repo.AddAsync(category); await _repo.SaveChangesAsync(); return category; }
        public async Task<bool> UpdateAsync(Guid id, Action<Category> update) { var e = await _repo.GetByIdAsync(id); if (e == null) return false; update(e); await _repo.SaveChangesAsync(); return true; }
        public async Task<bool> DeleteAsync(Guid id) { var e = await _repo.GetByIdAsync(id); if (e == null) return false; _repo.Remove(e); await _repo.SaveChangesAsync(); return true; }
    }
}


