using Microsoft.AspNetCore.Mvc;

namespace MyProject.Controllers
{
    public class BeverageController : Controller
    {
        public IActionResult List()
        {
            return View();
        }

        public IActionResult Details()
        {
            return View();
        }
    }
}
