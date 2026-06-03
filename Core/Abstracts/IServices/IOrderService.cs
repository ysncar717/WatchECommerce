using Core.Concretes.DTOs;
using Core.Concretes.Enums;

namespace Core.Abstracts.IServices
{
    public interface IOrderService
    {
        Task<bool> CompleteOrderAsync(string userId, CheckoutDto checkoutDto);
    }
}
