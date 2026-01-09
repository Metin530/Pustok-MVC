using Microsoft.Build.Framework;
using Microsoft.EntityFrameworkCore;
using Pustok_MVC.Areas.Admin.ViewModels;
using Pustok_MVC.Models;
using Pustok_MVC.Models.Base;
using System.Drawing;
namespace Pustok_MVC.DAL
{


    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) { }
        public DbSet<Product> Products { get; set; }
        public DbSet<Category> Categories { get; set; }


    }
}
