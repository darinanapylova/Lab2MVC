using Microsoft.AspNetCore.Mvc;

namespace MojePrzepisy.Controllers
{
    public class HomeController1 : Controller
    {
        public IActionResult Index()
        {
            return View();
        }
    }
}
