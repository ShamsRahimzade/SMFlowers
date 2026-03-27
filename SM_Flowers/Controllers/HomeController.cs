using System.Diagnostics;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using SM_Flowers.DAL;
using SM_Flowers.Models;
using SM_Flowers.ViewModels;

namespace SM_Flowers.Controllers
{

	public class HomeController : Controller
	{
		private readonly AppDbContext _context;

		public HomeController(AppDbContext context)
        {
			_context = context;
		}
        public IActionResult Index()
		{
			List<Slide> slides= _context.Slides.OrderBy(s=>s.Id).Take(2).ToList();
			List<Product> products = _context.products.Include(p=>p.ProductImages).ToList();
			HomeVM home = new HomeVM
			{
				Slides = slides,
				Products = products
			};
			return View(home);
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