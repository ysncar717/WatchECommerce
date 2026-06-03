using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Core.Concretes.Entities;
using Core.Concretes.Enums;

namespace Core.Concretes.DTOs
{
    public class OrderDto
    {
       public int Id { get; set; }
       public IEnumerable<OrderItemDto> Items { get; set; } = new List<OrderItemDto>();
       public OrderStatus Status { get; set; }

    }
    public class OrderItemDto
    {
        public int ProductId { get; set; }
        public string ProductName { get; set; } = null!;
        public string? ProductImage { get; set; }
        public decimal ListPrice { get; set; }
        public decimal DiscountValue { get; set; }
        public int Quantity { get; set; }
    }
}
