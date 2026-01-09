using Microsoft.AspNetCore.Mvc;

namespace Pustok_MVC.Controllers
{
    public class ShopController : Controller
    {
        public IActionResult Index()
        {
            return View();
        }
    }
}
