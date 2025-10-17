using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using MyStore.Application.Abstractions.Repositories;
using MyStore.Domain.Entities;
using MyStore.Infrastructure.Persistence;

namespace MyStore.Infrastructure.Repositories
{
    public class CategoryRepository : ICategoryRepository
    {
        private readonly AppDbContext _db;
        public CategoryRepository(AppDbContext db) { _db = db; }
        public async Task AddAsync(Category category) => await _db.Categories.AddAsync(category);
        public async Task<List<Category>> GetAllAsync() => await _db.Categories.ToListAsync();
        public async Task<Category?> GetByIdAsync(Guid id) => await _db.Categories.FirstOrDefaultAsync(c => c.Id == id);
        public void Remove(Category category) => _db.Categories.Remove(category);
        public Task SaveChangesAsync() => _db.SaveChangesAsync();
    }
}


