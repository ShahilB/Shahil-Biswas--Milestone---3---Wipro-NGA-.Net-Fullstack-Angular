using Microsoft.AspNetCore.Mvc;

namespace RoleBasedProductApp.Controllers
{
    public class HomeController : Controller
    {
        public IActionResult Index()
        {
            return View();
        }
    }
}
