using Microsoft.AspNetCore.Mvc;
using Microsoft.Build.Framework;
using Pustok_MVC.DAL;
using Pustok_MVC.Models;
using Pustok_MVC.ViewModels;

namespace Pustok_MVC.Controllers
{
    public class HomeController : Controller
    {
        private readonly ILogger<HomeController> _logger;
        private readonly AppDbContext _context;


        public HomeController(
            ILogger<HomeController> logger,
            AppDbContext context)
        {
            _logger = logger;
            _context = context;
        }

        public async Task<IActionResult> Index()
        {
            HomeVM vm = new HomeVM()
            {
                Products =  _context.Products.ToList()
            };
            return View(vm);
        }

        //public IActionResult Index()
        //{

        //List<Product> product = new List<Product>();
        //{
        //    new Product()
        //    {

        //        Author = "Apple",
        //        Details = "Lorem ipsun dolar",
        //        Image = "product-1.jpg",
        //        Price = 500,
        //        PriceOld = 800,
        //        PriceDiscount = 30
        //    };
        //    new Product()
        //    {

        //        Author = "wpple",
        //        Details = "Lorem ipsun dolar",
        //        Image = "product-2.jpg",
        //        Price = 500,
        //        PriceOld = 800,
        //        PriceDiscount = 30
        //    };
        //    new Product()
        //    {

        //        Author = "epple",
        //        Details = "Lorem ipsun dolar",
        //        Image = "product-3.jpg",
        //        Price = 500,
        //        PriceOld = 800,
        //        PriceDiscount = 30
        //    };
        //    new Product()
        //    {

        //        Author = "tpple",
        //        Details = "Lorem ipsun dolar",
        //        Image = "product-4.jpg",
        //        Price = 500,
        //        PriceOld = 800,
        //        PriceDiscount = 30
        //    };
        //    new Product()
        //    {

        //        Author = "ypple",
        //        Details = "Lorem ipsun dolar",
        //        Image = "product-5.jpg",
        //        Price = 500,
        //        PriceOld = 800,
        //        PriceDiscount = 30
        //    };
        //    new Product()
        //    {

        //        Author = "opple",
        //        Details = "Lorem ipsun dolar",
        //        Image = "product-6.jpg",
        //        Price = 500,
        //        PriceOld = 800,
        //        PriceDiscount = 30
        //    };
        //    new Product()
        //    {

        //        Author = "gpple",
        //        Details = "Lorem ipsun dolar",
        //        Image = "product-7.jpg",
        //        Price = 500,
        //        PriceOld = 800,
        //        PriceDiscount = 30
        //    };
        //    new Product()
        //    {

        //        Author = "vpple",
        //        Details = "Lorem ipsun dolar",
        //        Image = "product-8.jpg",
        //        Price = 500,
        //        PriceOld = 800,
        //        PriceDiscount = 30
        //    };
        //    new Product()
        //    {

        //        Author = "spple",
        //        Details = "Lorem ipsun dolar",
        //        Image = "product-9.jpg",
        //        Price = 500,
        //        PriceOld = 800,
        //        PriceDiscount = 30
        //    };
        //    new Product()
        //    {

        //        Author = "hpple",
        //        Details = "Lorem ipsun dolar",
        //        Image = "product-10.jpg",
        //        Price = 500,
        //        PriceOld = 800,
        //        PriceDiscount = 30
        //    };
        //}
        //HomeVM vm = new HomeVM()
        //{
        //    Products = product
        //};
        //return View(vm);



    }
}
