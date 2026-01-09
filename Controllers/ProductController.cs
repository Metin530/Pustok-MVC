using Microsoft.AspNetCore.Mvc;

namespace Pustok_MVC.Controllers
{
    public class ProductController : Controller
    {
        public IActionResult Index()
        {
            return View();
        }
    }
}
