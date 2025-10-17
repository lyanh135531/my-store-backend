using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using MyStore.Application.Abstractions.Repositories;
using MyStore.Domain.Entities;
using MyStore.Infrastructure.Persistence;

namespace MyStore.Infrastructure.Repositories
{
    public class OrderRepository : IOrderRepository
    {
        private readonly AppDbContext _db;
        public OrderRepository(AppDbContext db) { _db = db; }
        public async Task AddAsync(Order order) => await _db.Orders.AddAsync(order);
        public async Task<List<Order>> GetAllWithDetailsAsync() => await _db.Orders.Include(o => o.Customer).Include(o => o.Items).ThenInclude(i => i.Product).ToListAsync();
        public async Task<Order?> GetByIdWithDetailsAsync(Guid id) => await _db.Orders.Include(o => o.Customer).Include(o => o.Items).ThenInclude(i => i.Product).FirstOrDefaultAsync(o => o.Id == id);
        public Task SaveChangesAsync() => _db.SaveChangesAsync();
    }
}


