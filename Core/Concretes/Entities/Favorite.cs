using Core.Abstracts.Bases;

namespace Core.Concretes.Entities
{
    public class Favorite : BaseEntity
    {
        public int Id { get; set; }
        public int UserId { get; set; }
        public int ProductId { get; set; }
        public DateTime AddedDate { get; set; } = DateTime.Now;

        // Navigation Properties
        public virtual ApplicationUser? User { get; set; }
        public virtual Product? Product { get; set; }
    }
}
