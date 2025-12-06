using Microsoft.AspNetCore.Mvc;

namespace aspnetintro.Controllers
{
    public class HomeController:Controller
    {
        public IActionResult Index()
        {
            return View();
        }
    }
}
