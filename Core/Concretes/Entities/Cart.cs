using Core.Abstracts.Bases;

namespace Core.Concretes.Entities
{
    public class Cart : BaseEntity
    {
        // Foreign Keys
        public string UserId { get; set; } = null!;

        // Navigation Properties
        public virtual ICollection<CartItem> Items { get; set; } = new List<CartItem>();
        public virtual ApplicationUser User { get; set; } = null!;
    }
}
