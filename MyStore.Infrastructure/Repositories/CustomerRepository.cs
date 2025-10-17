using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using MyStore.Application.Abstractions.Repositories;
using MyStore.Domain.Entities;
using MyStore.Infrastructure.Persistence;

namespace MyStore.Infrastructure.Repositories
{
    public class CustomerRepository : ICustomerRepository
    {
        private readonly AppDbContext _db;
        public CustomerRepository(AppDbContext db) { _db = db; }
        public async Task AddAsync(Customer customer) => await _db.Customers.AddAsync(customer);
        public async Task<List<Customer>> GetAllAsync() => await _db.Customers.ToListAsync();
        public async Task<Customer?> GetByIdAsync(Guid id) => await _db.Customers.FirstOrDefaultAsync(c => c.Id == id);
        public void Remove(Customer customer) => _db.Customers.Remove(customer);
        public Task SaveChangesAsync() => _db.SaveChangesAsync();
    }
}


