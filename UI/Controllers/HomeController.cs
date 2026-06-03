using System.Diagnostics;
using Core.Abstracts.IServices;
using Microsoft.AspNetCore.Mvc;
using UI.Models;

namespace UI.Controllers
{
    public class HomeController : Controller
    {
        private readonly IShowroomService service;

        public HomeController(IShowroomService service)
        {
            this.service = service;
        }

        public async Task<IActionResult> Index(string? category, string? brand)
        {
            var result = await service.GetProductsAsync();
            if (result.IsSuccess)
            {
                ViewBag.Categories = result.Data.Select(x => x.CategoryName).Distinct().ToList();
                ViewBag.Brands = result.Data.Select(x => x.BrandName).Distinct().ToList();

                ViewBag.SelectedCategory = category;
                ViewBag.SelectedBrand = brand;

                var filteredProducts = result.Data;

                if (!string.IsNullOrEmpty(category))
                {
                    filteredProducts = filteredProducts.Where(x => x.CategoryName == category).ToList();
                }
               
                if (!string.IsNullOrEmpty(brand))
                {
                    filteredProducts = filteredProducts.Where(x => x.BrandName == brand).ToList();
                }

                return View(filteredProducts);
            }
            return View();
        }   

        public IActionResult Privacy()
        {
            return View();
        }

        [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
        public IActionResult Error()
        {
            return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
        }
    }
}
