using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using MyStore.Application.Abstractions.Repositories;
using MyStore.Domain.Entities;
using MyStore.Infrastructure.Persistence;

namespace MyStore.Infrastructure.Repositories
{
    public class ProductRepository : IProductRepository
    {
        private readonly AppDbContext _db;
        public ProductRepository(AppDbContext db) { _db = db; }
        public async Task AddAsync(Product product) => await _db.Products.AddAsync(product);
        public async Task<List<Product>> GetAllAsync() => await _db.Products.Include(p => p.Category).ToListAsync();
        public async Task<Product?> GetByIdAsync(Guid id) => await _db.Products.Include(p => p.Category).FirstOrDefaultAsync(p => p.Id == id);
        public void Remove(Product product) => _db.Products.Remove(product);
        public Task SaveChangesAsync() => _db.SaveChangesAsync();
    }
}


