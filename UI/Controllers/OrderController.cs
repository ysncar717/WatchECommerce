using Core.Abstracts.IServices;
using Core.Concretes.DTOs;
using Core.Concretes.Entities;
using Core.Concretes.Enums;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;

namespace UI.Controllers
{
    [Authorize]
    public class OrderController : Controller
    {
        private readonly IOrderService _orderService;
        private readonly UserManager<ApplicationUser> _userManager;
        
        public OrderController(IOrderService orderService, UserManager<ApplicationUser> userManager)
        {
            _orderService = orderService;
            _userManager = userManager;
        }
       
        [HttpGet]
        public IActionResult Create()
        {
            
            return View(new CheckoutDto());
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(CheckoutDto model)
        {
            if (!ModelState.IsValid)
            {
                return View(model);
            }

            string? userId = _userManager.GetUserId(User);
            if (string.IsNullOrEmpty(userId))
            {
                return RedirectToAction("Login", "Accounts");
            }

            try
            {
                bool isSuccess = await _orderService.CompleteOrderAsync(userId, model);

                if (isSuccess)
                {
                    
                    return RedirectToAction("Success");
                }

                ModelState.AddModelError("", "Sipariş kaydedilirken bir hata oluştu.");
                return View(model);
            }
            catch (Exception ex)
            {
                
                ModelState.AddModelError("", ex.Message);
                return View(model);
            }
        }

        
        public IActionResult Success()
        {
            return View();
        }

    }
}
