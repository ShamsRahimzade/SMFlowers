using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using SM_Flowers.DAL;
using SM_Flowers.Models;

namespace SM_Flowers.Controllers
{
    public class ProductController : Controller
    {
        private readonly AppDbContext _context;

        public ProductController(AppDbContext context)
        {
            _context = context;
        }
        public IActionResult Detail(int? id)
        {
            if (id<=0)
            {
                return BadRequest();
            }
            Product product = _context.products.
                Include(p=>p.Category).
                Include(p=>p.season).
                Include(p=>p.ProductColors).ThenInclude(c=>c.Color).
                FirstOrDefault(p => p.Id == id);
            if (product is null)
            {
                return NotFound();
            }
            return View(product);
        }
    }
}
