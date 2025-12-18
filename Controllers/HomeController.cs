using System;
using System.Diagnostics;
using ECommerceProject.Data;
using ECommerceProject.Models;
using ECommerceProject.Services;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace ECommerceProject.Controllers
{
    public class HomeController : Controller
    {
        private readonly ILogger<HomeController> _logger;
        private readonly IProductService _productService;

        public HomeController(ILogger<HomeController> logger, IProductService productService)
        {
            _logger = logger;
            _productService = productService;
        }

        public async Task<IActionResult> Index(int? categorieId, string searchTerm, int page = 1, int pageSize = 4) // Changed pageSize to 4 as requested
        {
            // 1. Get Base Query
            var allProducts = await _productService.GetAllProduitsAsync();
            var filteredProducts = allProducts.AsQueryable();

            // 2. Filter by Category
            if (categorieId.HasValue)
            {
                filteredProducts = filteredProducts.Where(p => p.IdCategorie == categorieId.Value);
            }

            // 3. Search
            if (!string.IsNullOrWhiteSpace(searchTerm))
            {
                filteredProducts = filteredProducts.Where(p => 
                    p.NomProduit.Contains(searchTerm, StringComparison.OrdinalIgnoreCase) || 
                    (p.DescriptionProduit != null && p.DescriptionProduit.Contains(searchTerm, StringComparison.OrdinalIgnoreCase)));
            }
            
            // Note: IProductService methods return List, so I am filtering in memory here which is fine for small dataset.
            //Ideally Service should accept criteria to filter in DB. 
            //For now, replicating logic from ProductController but merged.

            var resultList = filteredProducts.ToList();

            int totalItems = resultList.Count;
            int totalPages = (int)Math.Ceiling(totalItems / (double)pageSize);
            if (totalPages < 1) totalPages = 1;

            if (page > totalPages) page = totalPages;
            if (page < 1) page = 1;

            var produitsPage = resultList
                .Skip((page - 1) * pageSize)
                .Take(pageSize)
                .ToList();

            ViewBag.Categories = await _productService.GetAllCategoriesAsync();
            ViewBag.SelectedCategorie = categorieId;
            ViewBag.SearchTerm = searchTerm;
            ViewBag.CurrentPage = page;
            ViewBag.TotalPages = totalPages;

            // Preserve query string for pagination
            ViewBag.PageSize = pageSize;

            return View(produitsPage);
        }

        [HttpPost]
        public IActionResult Search(string searchTerm)
        {
            return RedirectToAction("Index", new { searchTerm = searchTerm });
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
