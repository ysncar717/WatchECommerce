using Core.Abstracts.Bases;

namespace Core.Concretes.Entities
{
    public class Brand : BaseEntity
    {
        public string Name { get; set; } = null!;
        public string? Description { get; set; }

        // Navigation Properties
        public virtual ICollection<Product> Products { get; set; } = new List<Product>();
    }

}
