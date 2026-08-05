using Microsoft.AspNetCore.Mvc;
using StudentWebsite.Models;
namespace StudentWebsite.Controllers
{
    public class StudentController : Controller
    {

        public IActionResult Message()
        {
            return Content("Hello there how u doing");
        }
        public IActionResult Index()
        {
            return View();
        }

        public IActionResult StudentDetails()
        {
            return View();
        }

    }
}
