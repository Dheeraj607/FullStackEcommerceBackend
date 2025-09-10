using Microsoft.AspNetCore.Mvc;
using ECommerceAPI.Data;
using ECommerceAPI.Models;

namespace ECommerceAPI.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class ProductsController : ControllerBase
    {
        // ✅ GET: api/products?q=...&category=...&minPrice=...&maxPrice=...&page=1&pageSize=8
        [HttpGet]
        public IActionResult GetProducts(
            string? q,
            string? category,
            decimal? minPrice,
            decimal? maxPrice,
            int page = 1,
            int pageSize = 10)
        {
            var products = ProductData.Products.AsQueryable();

            // 🔍 Search by name
           // 🔍 Search by name
if (!string.IsNullOrWhiteSpace(q))
{
    products = products.Where(p =>
        p.Name.StartsWith(q, StringComparison.OrdinalIgnoreCase));
}


            // 🏷️ Filter by category
            if (!string.IsNullOrWhiteSpace(category))
            {
                products = products.Where(p =>
                    p.Category.Equals(category, StringComparison.OrdinalIgnoreCase));
            }

            // 💰 Price range
            if (minPrice.HasValue)
            {
                products = products.Where(p => p.Price >= minPrice.Value);
            }
            if (maxPrice.HasValue)
            {
                products = products.Where(p => p.Price <= maxPrice.Value);
            }

            // 📄 Pagination
            var total = products.Count();
            var items = products
                .Skip((page - 1) * pageSize)
                .Take(pageSize)
                .ToList();

            // Return structured response
            return Ok(new { total, items });
        }

        // ✅ GET: api/products/categories
     // ✅ GET: api/products/categories
[HttpGet("categories")]
public IActionResult GetCategories()
{
    var categories = new List<string>
    {
        "Books",
        "Electronics",
        "Fashion",
        "Home & Kitchen",
        "Sports"
    };

    return Ok(categories);
}

    }
}
