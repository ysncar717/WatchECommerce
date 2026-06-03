using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Core.Concretes.DTOs
{
    public class CartDto
    {
        public string UserId { get; set; } = null!;
        public decimal TotalPrice => CartItems != null ? CartItems.Sum(x => x.DiscountedPrice * x.Quantity) : 0;
        public List<CartItemDto> CartItems {  get; set; } = new List<CartItemDto>();
    }
    public class CartItemDto
    {
        public int ProductId { get; set; }
        public string ProductName { get; set; } = null!;
        public string? ProductImage { get; set; }
        public decimal Price { get; set; }
        public decimal DiscountedPrice { get; set; }  
        public decimal DiscountAmount {  get; set; }
        public bool IsInStock { get; set; }
        public decimal UnitPrice {  get; set; }
        public int Quantity { get; set; }
        public decimal TotalPrice => (UnitPrice * Quantity) - DiscountAmount;

    }
}
