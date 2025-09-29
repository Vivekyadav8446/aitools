using Microsoft.AspNetCore.Mvc;
using aitools.Models;
using aitools.Data;

namespace aitools.Controllers
{
    public class HomeController : Controller
    {
        private readonly ILogger<HomeController> _logger;
        private readonly AppDbContext _context;

        public HomeController(ILogger<HomeController> logger, AppDbContext context)
        {
            _logger = logger;
            _context = context;
        }

        public IActionResult Index()
        {
            return View();
        }

        public IActionResult Privacy()
        {
            return View();
        }

        // GET: Home/Appointment
        public IActionResult Appointment()
        {
            return View();
        }

        // POST: Home/Appointment
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Appointment(Patient patient)
        {
            if (ModelState.IsValid)
            {
                _context.Patients.Add(patient);
                await _context.SaveChangesAsync();
                TempData["SuccessMessage"] = "Your appointment was created successfully!";
                return RedirectToAction("AppointmentSuccess");
            }
            return View(patient);
        }

        // GET: Home/AppointmentSuccess
        public IActionResult AppointmentSuccess()
        {
            return View();
        }

        [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
        public IActionResult Error()
        {
            return View(new ErrorViewModel { RequestId = System.Diagnostics.Activity.Current?.Id ?? HttpContext.TraceIdentifier });
        }
    }
}