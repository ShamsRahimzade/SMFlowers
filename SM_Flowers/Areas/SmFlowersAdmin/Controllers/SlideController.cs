using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using SM_Flowers.DAL;
using SM_Flowers.Models;

namespace SM_Flowers.Areas.SmFlowersAdmin.Controllers
{

    [Area("SmFlowersAdmin")]
    public class SlideController : Controller
    {
        private readonly AppDbContext _context;
        private readonly IWebHostEnvironment _env;

        public SlideController(AppDbContext context,IWebHostEnvironment env)
        {
            _context = context;
            _env = env;
        }
        public async Task< IActionResult>  Index()
        {
            List<Slide> slides = await _context.Slides.ToListAsync();
            return View(slides);
        }
        public IActionResult Create()
        {
            return View();
        }
        [HttpPost]
        public async Task<IActionResult> Create(Slide slide)
        {
            if (slide.photo is null){ModelState.AddModelError("photo", "sekil duzgun sec"); }
            if (!slide.photo.ContentType.Contains("image/")) { ModelState.AddModelError("photo", "tip uygun deil duzgun yaz"); return View(); }
            if (slide.photo.Length > 2 * 1024 * 1024) { ModelState.AddModelError("photo", "File olcusu 2 mbdan cox olmaz"); return View(); }


            string filename = Guid.NewGuid().ToString()+slide.photo.FileName;
            string path = Path.Combine(_env.WebRootPath, @"assets/images/website-images", filename);
            FileStream file = new FileStream(path, FileMode.Create);

                

            await slide.photo.CopyToAsync(file);
            file.Close();
            slide.Image = filename;
            await _context.Slides.AddAsync(slide);
            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        
            //return View();
        }
    }
}
