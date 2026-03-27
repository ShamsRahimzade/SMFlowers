using Microsoft.AspNetCore.Mvc;

namespace SM_Flowers.Areas.SmFlowersAdmin.Controllers
{
    [Area("SmFlowersAdmin")]
    public class HomeController : Controller
    {
        public IActionResult Index()
        {
            return View();
        }
    }
}
