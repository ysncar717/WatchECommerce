using Core.Abstracts.IServices;
using Core.Concretes.Entities;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;

namespace UI.Controllers
{
    [Authorize]
    public class ShopController : Controller
    {
        private readonly IShopService service;
        private readonly UserManager<ApplicationUser> userManager;
        public ShopController(IShopService service, UserManager<ApplicationUser> userManager)
        {
            this.service = service;
            this.userManager = userManager;
        }
       
        public async Task<IActionResult> Index()
        {
            string? uid = userManager.GetUserId(User);

            if (!string.IsNullOrEmpty(uid))
            {
                var currentCart = await service.GetCartAsync(uid);
                return View(currentCart);
            }

            return RedirectToAction("index", "home");
        }

        public async Task<IActionResult> AddToCart(int? pid, int? id, int quantity = 1)
        {
            int productId = pid ?? id ?? 0;

            if (productId == 0)
            {
                
                return RedirectToAction("Index", "Home");
            }

            string? uid = userManager.GetUserId(User);

            if (!string.IsNullOrEmpty(uid))
            {
                await service.AddToCartAsync(uid, productId, quantity);
            }

            return RedirectToAction("index");
        }
        
        public async Task<IActionResult> RemoveFromCart(int? pid, int? id)
        {
           
            int productId = pid ?? id ?? 0;

            if (productId == 0)
            {
                return RedirectToAction("index");
            }

            string? uid = userManager.GetUserId(User);

            if (!string.IsNullOrEmpty(uid))
            {
                await service.RemoveFromCartAsync(uid, productId);
            }
            return RedirectToAction("index");
        }

    }
}
