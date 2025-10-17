using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using MyStore.Domain.Entities;

namespace MyStore.Application.Abstractions.Repositories
{
    public interface IOrderRepository
    {
        Task<List<Order>> GetAllWithDetailsAsync();
        Task<Order?> GetByIdWithDetailsAsync(Guid id);
        Task AddAsync(Order order);
        Task SaveChangesAsync();
    }
}


