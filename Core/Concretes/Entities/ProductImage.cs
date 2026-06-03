using Core.Abstracts.Bases;

namespace Core.Concretes.Entities
{
    public class ProductImage : BaseEntity
    {
        public int Id { get; set; }
        public string ImageUrl { get; set; } = null!;
        public bool IsCoverImage { get; set; } = false;

        // Foreign Keys
        public int ProductId { get; set; }

        // Navigation Properties
        public virtual Product? Product { get; set; }
    }
}
