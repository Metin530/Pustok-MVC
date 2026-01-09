using Microsoft.AspNetCore.Mvc;
using Pustok_MVC.DAL;
using Pustok_MVC.Models;    
using Pustok_MVC.ViewModels;
using Microsoft.EntityFrameworkCore;

namespace Pustok_MVC.Areas.Admin.Controllers
{
    public class HomeController : Controller
    {
        [Area("Admin")]
       
        
            public IActionResult Index()
            {
                return View();
            }
        
    }
}
