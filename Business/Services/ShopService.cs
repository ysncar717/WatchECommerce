using AutoMapper;
using Core.Abstracts;
using Core.Abstracts.IServices;
using Core.Concretes.DTOs;
using Core.Concretes.Entities;

namespace Business.Services
{
    public class ShopService : IShopService
    {
        private readonly IUnitOfWork unitOfWork;
        private readonly IMapper mapper;

        public ShopService(IUnitOfWork unitOfWork, IMapper mapper)
        {
            this.unitOfWork = unitOfWork;
            this.mapper = mapper;
        }

        public async Task AddToCartAsync(string userId, int productId, int quantity = 1)
        {
            
            var cart = await getCart(userId);
            if (cart == null)
            {
                throw new Exception("Sepet sistemi yüklenemedi.");
            }

            if (cart.Items == null)
            {
                cart.Items = new List<CartItem>();
            }

            
            var existingItem = cart.Items.FirstOrDefault(x => x.ProductId == productId);

            if (existingItem != null)
            {
                int newQuantity = existingItem.Quantity + quantity;
                if (newQuantity > 0)
                {
                    existingItem.Quantity = newQuantity;
                    await unitOfWork.CartItemRepository.UpdateAsync(existingItem);
                }
                else
                {
                    await unitOfWork.CartItemRepository.DeleteAsync(existingItem);
                }
            }
            else
            {
                // Ürün sistemde var mı kontrolü
                var productResult = await unitOfWork.ProductRepository.FindFirstAsync(p => p.Id == productId);
                if (!productResult.IsSuccess || productResult.Data == null)
                {
                    throw new Exception("Eklenecek ürün sistemde bulunamadı.");
                }

                // Veritabanı kısıtlamalarına tam uyumlu yeni sepet kalemi
                CartItem newCartItem = new()
                {
                    CartId = cart.Id,
                    ProductId = productId,
                    Quantity = quantity,
                    UnitPrice = productResult.Data.Price, 
                    AddedDate = DateTime.Now,            
                    Active = true
                };
                await unitOfWork.CartItemRepository.CreateAsync(newCartItem);
            }

           
            var commitResult = await unitOfWork.CommitAsync();
            if (commitResult != null && !commitResult.IsSuccess)
            {
               
                throw new Exception($"Veritabanı kaydetmeyi reddetti! Gerçek Hata Detayı: {commitResult.Message}");
            }
        }

        public async Task<CartDto> GetCartAsync(string userId)
        {
            var cart = await getCart(userId);
            return mapper.Map<CartDto>(cart);
        }

        public async Task RemoveFromCartAsync(string UserId, int productId)
        {
            var cart = await getCart(UserId);
            if (cart == null || cart.Items == null) return;

            var existingItem = cart.Items.FirstOrDefault(x => x.ProductId == productId);

            if (existingItem != null)
            {
                await unitOfWork.CartItemRepository.DeleteAsync(existingItem);
                await unitOfWork.CommitAsync();
            }
        }

        private async Task<Cart> getCart(string userId)
        {
            var result = await unitOfWork.CartRepository.FindManyAsync(c => c.UserId == userId && c.Active, "Items.Product.Images");

            if (result.IsSuccess && result.Data != null && result.Data.Any())
            {
                return result.Data.FirstOrDefault();
            }
            else
            {
                var newCart = new Cart
                {
                    UserId = userId,
                    Active = true,
                    CreatedAt = DateTime.Now
                };

                await unitOfWork.CartRepository.CreateAsync(newCart);
                var commitResult = await unitOfWork.CommitAsync();

                if (commitResult.IsSuccess)
                {
                    return newCart;
                }
                else
                {
                    throw new Exception($"Kullanıcıya ait yeni bir sepet oturumu açılamadı. Hata: {commitResult.Message}");
                }
            }
        }

    }
}
