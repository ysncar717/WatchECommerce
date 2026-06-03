using Core.Abstracts.Bases;

namespace Core.Concretes.Entities
{
    public class OrderItem : BaseEntity
    {
       public int Id { get; set; }
       public int Quantity { get; set; }
       public int OrderId { get; set; }
       public virtual Order? Order { get; set; }
       public int ProductId { get; set; }
       public virtual Product? Product { get; set; }
       public decimal ListPrice { get; set; }
       public decimal UnitPrice { get; set; } = 0;
        public decimal DiscountRate { get; set; }
    }
}
