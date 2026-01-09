using Microsoft.AspNetCore.Mvc;

namespace Pustok_MVC.Controllers
{
    public class BlogController : Controller
    {
        public IActionResult Index()
        {
            return View();
        }
    }
}
