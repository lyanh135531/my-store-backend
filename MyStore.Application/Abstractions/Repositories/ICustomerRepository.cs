using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using MyStore.Domain.Entities;

namespace MyStore.Application.Abstractions.Repositories
{
    public interface ICustomerRepository
    {
        Task<List<Customer>> GetAllAsync();
        Task<Customer?> GetByIdAsync(Guid id);
        Task AddAsync(Customer customer);
        Task SaveChangesAsync();
        void Remove(Customer customer);
    }
}


