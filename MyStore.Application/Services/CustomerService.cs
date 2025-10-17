using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using MyStore.Application.Abstractions.Repositories;
using MyStore.Domain.Entities;

namespace MyStore.Application.Services
{
    public interface ICustomerService
    {
        Task<List<Customer>> GetAllAsync();
        Task<Customer?> GetAsync(Guid id);
        Task<Customer> CreateAsync(Customer customer);
        Task<bool> UpdateAsync(Guid id, Action<Customer> update);
        Task<bool> DeleteAsync(Guid id);
    }

    public class CustomerService : ICustomerService
    {
        private readonly ICustomerRepository _repo;
        public CustomerService(ICustomerRepository repo) { _repo = repo; }
        public Task<List<Customer>> GetAllAsync() => _repo.GetAllAsync();
        public Task<Customer?> GetAsync(Guid id) => _repo.GetByIdAsync(id);
        public async Task<Customer> CreateAsync(Customer customer) { await _repo.AddAsync(customer); await _repo.SaveChangesAsync(); return customer; }
        public async Task<bool> UpdateAsync(Guid id, Action<Customer> update) { var e = await _repo.GetByIdAsync(id); if (e == null) return false; update(e); await _repo.SaveChangesAsync(); return true; }
        public async Task<bool> DeleteAsync(Guid id) { var e = await _repo.GetByIdAsync(id); if (e == null) return false; _repo.Remove(e); await _repo.SaveChangesAsync(); return true; }
    }
}


