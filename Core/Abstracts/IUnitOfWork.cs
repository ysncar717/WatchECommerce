using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Core.Abstracts.IRepositories;
using Utilities.Responses;


namespace Core.Abstracts
{
    public interface IUnitOfWork : IAsyncDisposable
    {
         IProductRepository ProductRepository { get; }
         IProductImageRepository ProductImageRepository { get; }
         IProductAttributeRepository ProductAttributeRepository { get; }
         ICategoryRepository CategoryRepository { get; }
         ISubCategoryRepository SubCategoryRepository { get; }
         IBrandRepository BrandRepository { get; }
         ICartRepository CartRepository { get; }
         ICartItemRepository CartItemRepository { get; }
         IOrderRepository OrderRepository { get; }
         IOrderItemRepository OrderItemRepository { get; }
         IFavoriteRepository FavoriteRepository { get; }
         Task<IResult> CommitAsync();

    }
}
