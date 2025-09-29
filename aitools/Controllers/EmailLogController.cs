using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using aitools.Models;
using aitools.Data;
using aitools.Services;

namespace aitools.Controllers
{
    public class EmailLogController : Controller
    {
        private readonly IEmailService _emailService;
        private readonly AppDbContext _context;

        public EmailLogController(IEmailService emailService, AppDbContext context)
        {
            _emailService = emailService;
            _context = context;
        }

        public async Task<IActionResult> Index()
        {
            if (HttpContext.Session.GetString("IsAdminLoggedIn") != "true")
            {
                return RedirectToAction("Login", "Admin");
            }

            var emailLogs = await _emailService.GetEmailLogsAsync();
            var stats = await GetEmailStatisticsAsync();

            ViewBag.EmailStats = stats;
            return View(emailLogs);
        }

        [HttpPost]
        public async Task<IActionResult> RetryFailedEmails()
        {
            if (HttpContext.Session.GetString("IsAdminLoggedIn") != "true")
            {
                return RedirectToAction("Login", "Admin");
            }

            var success = await _emailService.RetryFailedEmailsAsync();

            if (success)
            {
                TempData["SuccessMessage"] = "Successfully retried failed emails. Check the logs for results.";
            }
            else
            {
                TempData["ErrorMessage"] = "No failed emails to retry or all retries failed.";
            }

            return RedirectToAction("Index");
        }

        private async Task<dynamic> GetEmailStatisticsAsync()
        {
            var stats = await _context.EmailLogs
                .GroupBy(e => e.Status)
                .Select(g => new { Status = g.Key, Count = g.Count() })
                .ToListAsync();

            var total = stats.Sum(s => s.Count);
            var sent = stats.FirstOrDefault(s => s.Status == "Sent")?.Count ?? 0;
            var failed = stats.FirstOrDefault(s => s.Status == "Failed")?.Count ?? 0;
            var pending = stats.FirstOrDefault(s => s.Status == "Pending")?.Count ?? 0;

            return new
            {
                Total = total,
                Sent = sent,
                Failed = failed,
                Pending = pending,
                SuccessRate = total > 0 ? (sent * 100.0 / total).ToString("0.00") : "0.00"
            };
        }
    }
}