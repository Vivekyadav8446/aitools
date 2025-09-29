using Microsoft.AspNetCore.Mvc;
using aitools.Data;

namespace aitools.Controllers
{
    public class HomeController : Controller
    {
        public IActionResult Index()
        {
            return View();
        }
    }
}