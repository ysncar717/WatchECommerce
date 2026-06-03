using System.Net.Http.Json;
using AutoMapper;
using Core.Abstracts;
using Core.Abstracts.IServices;
using Core.Concretes.DTOs;
using Core.Concretes.Entities;
using Core.Concretes.Enums;
using Data;

namespace Business.Services
{
    public class OrderService : IOrderService
    {
       private readonly IUnitOfWork _unitOfWork;
       private readonly IPaymentService _paymentService;

        public OrderService(IUnitOfWork unitOfWork, IPaymentService paymentService)
        {
           _unitOfWork = unitOfWork;
           _paymentService = paymentService;
        }

        public async Task<bool> CompleteOrderAsync(string userId, CheckoutDto checkoutDto)
        {
            var cartResult = await _unitOfWork.CartRepository.FindManyAsync(c => c.UserId == userId && c.Active, "Items.Product");
            
            if (!cartResult.IsSuccess || cartResult.Data == null || !cartResult.Data.Any())
            {
                throw new Exception("Ödeme yapılacak aktif bir sepet bulunamadı.");
            }

            var activeCart = cartResult.Data.FirstOrDefault();
            if (activeCart.Items == null || !activeCart.Items.Any())
            {
                throw new Exception("Sepetinizde ürün bulunmamaktadır.");
            }

            decimal totalAmount = activeCart.Items.Sum(item => item.Quantity * item.UnitPrice);

            bool paymentSuccess = await _paymentService.ProcessPaymentAsync(
                checkoutDto.CardNumber,
                checkoutDto.ExpireMonth,
                checkoutDto.ExpireYear,
                checkoutDto.Cvv,
                totalAmount
            );
            
            if (!paymentSuccess)
            {
                throw new Exception("Ödeme işlemi banka tarafından reddedildi. Lütfen kart bilgilerinizi kontrol edin.");
            }

            Order newOrder = new()
            {
                UserId = userId,
                OrderDate = DateTime.Now,
                TotalPrice = totalAmount,
                FirstName = checkoutDto.FirstName,
                LastName = checkoutDto.LastName,
                Address = checkoutDto.Address,
                City = checkoutDto.City,
                PhoneNumber = checkoutDto.PhoneNumber,
                Status = OrderStatus.Pending 
                
            };

            await _unitOfWork.OrderRepository.CreateAsync(newOrder);

            await _unitOfWork.CommitAsync();

            foreach (var cartItem in activeCart.Items)
            {
                OrderItem orderItem = new()
                {
                    OrderId = newOrder.Id,
                    ProductId = cartItem.ProductId,
                    Quantity = cartItem.Quantity,
                    UnitPrice = cartItem.UnitPrice 
                };
                await _unitOfWork.OrderItemRepository.CreateAsync(orderItem);
            }
          
            activeCart.Active = false;
            await _unitOfWork.CartRepository.UpdateAsync(activeCart);

            var commitResult = await _unitOfWork.CommitAsync();

            return commitResult.IsSuccess;
        }
    }
}
