using Microsoft.AspNetCore.Mvc;
using Pustok.DAL;

namespace Pustok.Controllers
{
    public class HomeController : Controller
    {
        private readonly AppDbContext _db;
        public HomeController(AppDbContext dbContext)
        {
            _db = dbContext;
        }
        public IActionResult Index()
        {
            return View();
        }
    }
}
