using Microsoft.AspNetCore.Mvc;
using Ecom.Data;
using Microsoft.EntityFrameworkCore;

namespace Ecom.Controllers
{
    /// <summary>
    /// Home controller - handles the main landing page
    /// </summary>
    public class HomeController : Controller
    {
        private readonly ApplicationDbContext _context;
        private readonly ILogger<HomeController> _logger;

        public HomeController(ApplicationDbContext context, ILogger<HomeController> logger)
        {
            _context = context;
            _logger = logger;
        }

        /// <summary>
        /// Displays the home page with featured products
        /// </summary>
        public async Task<IActionResult> Index()
        {
            // Get featured products (first 6 products)
            var products = await _context.Products
                .Take(6)
                .ToListAsync();

            return View(products);
        }
    }
}
