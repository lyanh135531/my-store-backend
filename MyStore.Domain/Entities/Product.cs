using System;
using System.Collections.Generic;

namespace MyStore.Domain.Entities
{
    public class Product : BaseEntity
    {
        public string Name { get; set; } = string.Empty;
        public string? Description { get; set; }
        public decimal Price { get; set; }
        public string Sizes { get; set; } = string.Empty; // e.g. "S,M,L,XL"
        public string Colors { get; set; } = string.Empty; // e.g. "Red,Blue,Black"
        public int StockQuantity { get; set; }
        public string? ImageUrl { get; set; }

        public Guid CategoryId { get; set; }
        public Category? Category { get; set; }

        public ICollection<OrderItem> OrderItems { get; set; } = new List<OrderItem>();
    }
}


