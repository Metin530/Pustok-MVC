using Microsoft.AspNetCore.Mvc;

namespace Pustok_MVC.Controllers
{
    public class AuthController : Controller
    {
        public IActionResult Index()
        {
            return View();
        }
    }
}
