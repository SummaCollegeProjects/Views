using Microsoft.AspNetCore.Mvc;

namespace Views.Controllers
{
    public class HelloWorldController : Controller
    {
        public IActionResult Index()
        {
            return View();
        }
    }
}
