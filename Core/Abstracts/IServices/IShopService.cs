using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Core.Concretes.DTOs;

namespace Core.Abstracts.IServices
{
    public interface IShopService
    {
        Task<CartDto> GetCartAsync(string userId);
        Task AddToCartAsync(string customerId, int productId, int quantity = 1);
        Task RemoveFromCartAsync(string customerId, int productId);
    }
}
