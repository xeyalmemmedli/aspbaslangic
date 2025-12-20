using aspnetintro.Models;
using Microsoft.AspNetCore.Mvc;

namespace aspnetintro.Controllers
{
    public class HomeController : Controller
    {
        public IActionResult Index()
        {
            Student student1 = new()
            {
                Id = 1,
                FullName = "John Doe",
                Age = 20
            };



            Student student2 = new()
            {
                Id = 12,
                FullName = "Umid Quluzade",
                Age = 20
            };

            List<Student> students = [student1, student2];
            return View(students);

        }
    }

}

