
using Microsoft.AspNetCore.Mvc;
using Shop.Models;

namespace Shop.Controllers
{
    public class ProductsController : Controller
    {
        static List<Product> products = new List<Product>
        {
            new Product { Id = 1, Name = "Laptop", Price = 25000, Category = "Electronics" },
            new Product { Id = 2, Name = "Headphones", Price = 1500, Category = "Electronics" },
            new Product { Id = 3, Name = "Mouse", Price = 500, Category = "Accessories" },
            new Product { Id = 4, Name = "Keyboard", Price = 1200, Category = "Accessories" },
            new Product { Id = 5, Name = "Monitor", Price = 7000, Category = "Electronics" }
        };

        public IActionResult Index()
        {
            return View(products);
        }

        public IActionResult Details(int id)
        {
            var product = products.FirstOrDefault(p => p.Id == id);

            if (product == null)
            {
                return NotFound();
            }

            return View(product);
        }
    }
}
