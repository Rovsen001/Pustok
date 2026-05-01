using Microsoft.AspNetCore.Mvc;

namespace Pustok.Controllers
{
    public class AuthController : Controller
    {
        public IActionResult Index()
        {
            return View();
        }
    }
}
