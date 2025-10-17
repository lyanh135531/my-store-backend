using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using MyStore.Application.Abstractions.Repositories;
using MyStore.Domain.Entities;
using MyStore.Domain.Enums;

namespace MyStore.Application.Services
{
    public interface IOrderService
    {
        Task<List<Order>> GetAllAsync();
        Task<Order?> GetAsync(Guid id);
        Task<Order> CreateAsync(Guid customerId, IEnumerable<(Guid productId, string size, string color, int quantity, decimal unitPrice)> items);
        Task<bool> UpdateStatusAsync(Guid id, OrderStatus status);
    }

    public class OrderService : IOrderService
    {
        private readonly IOrderRepository _orders;
        private readonly IProductRepository _products;

        public OrderService(IOrderRepository orders, IProductRepository products)
        {
            _orders = orders;
            _products = products;
        }

        public Task<List<Order>> GetAllAsync() => _orders.GetAllWithDetailsAsync();

        public Task<Order?> GetAsync(Guid id) => _orders.GetByIdWithDetailsAsync(id);

        public async Task<Order> CreateAsync(Guid customerId, IEnumerable<(Guid productId, string size, string color, int quantity, decimal unitPrice)> items)
        {
            var order = new Order { CustomerId = customerId, Status = OrderStatus.Pending };
            foreach (var i in items)
            {
                order.Items.Add(new OrderItem { ProductId = i.productId, Size = i.size, Color = i.color, Quantity = i.quantity, UnitPrice = i.unitPrice });
                var product = await _products.GetByIdAsync(i.productId);
                if (product != null) product.StockQuantity -= i.quantity;
            }
            order.TotalAmount = order.Items.Sum(x => x.UnitPrice * x.Quantity);
            await _orders.AddAsync(order);
            await _orders.SaveChangesAsync();
            return order;
        }

        public async Task<bool> UpdateStatusAsync(Guid id, OrderStatus status)
        {
            var order = await _orders.GetByIdWithDetailsAsync(id);
            if (order == null) return false;
            order.Status = status;
            await _orders.SaveChangesAsync();
            return true;
        }
    }
}


