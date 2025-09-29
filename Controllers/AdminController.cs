using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using aitools.Models;
using aitools.Data;

namespace aitools.Controllers
{
    public class AdminController : Controller
    {
        private readonly AppDbContext _context;

        public AdminController(AppDbContext context)
        {
            _context = context;
        }

        // GET: Admin/Login
        public IActionResult Login() => View();

        // POST: Admin/Login
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Login(Admin admin)
        {
            if (ModelState.IsValid)
            {
                var validAdmin = await _context.Admins
                    .FirstOrDefaultAsync(a => a.Username == admin.Username && a.Password == admin.Password);

                if (validAdmin != null)
                {
                    HttpContext.Session.SetString("IsAdminLoggedIn", "true");
                    return RedirectToAction("Index", "Patient");
                }
                ModelState.AddModelError("", "Invalid username or password");
            }
            return View(admin);
        }

        // GET: Admin/Logout
        public IActionResult Logout()
        {
            HttpContext.Session.Remove("IsAdminLoggedIn");
            return RedirectToAction("Index", "Home");
        }
    }
}