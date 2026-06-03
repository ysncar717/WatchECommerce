using Core.Concretes.Entities;
using Utilities.Generics;

namespace Core.Abstracts.IRepositories
{
    public interface IProductRepository : IRepository<Product> { }
    public interface IBrandRepository : IRepository<Brand> { }
    public interface ICategoryRepository : IRepository<Category> { }
    public interface ISubCategoryRepository : IRepository<Subcategory> { }
    public interface IProductImageRepository : IRepository<ProductImage> { }
    public interface IProductAttributeRepository : IRepository<ProductAttribute> { }
    public interface ICartRepository : IRepository<Cart> { }
    public interface ICartItemRepository : IRepository<CartItem> { }
    public interface IOrderRepository : IRepository<Order> { }
    public interface IOrderItemRepository : IRepository<OrderItem> { }
    public interface IFavoriteRepository : IRepository<Favorite> { }
}
