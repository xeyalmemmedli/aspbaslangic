using aspnetintro.Models;
using Microsoft.AspNetCore.Mvc;

namespace aspnetintro.Controllers
{
    public class ContactController : Controller
    {
        public IActionResult Index()
        {
            Student student = new()
            {
                Id = 1,
                FullName = "Xedice Elekberzade",
                Age = 19
            };
            return View(student);
        }
    }
}
