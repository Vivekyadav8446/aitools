using aitools.Models;
using aitools.Services;
using Microsoft.AspNetCore.Mvc;



namespace aitools.Controllers
{
    public class TestController : Controller
    {
        private readonly IEmailService _emailService;

        public TestController(IEmailService emailService)
        {
            _emailService = emailService;
        }

        [HttpGet]
        public async Task<IActionResult> TestEmail()
        {
            try
            {
                var testAppointment = new Patient
                {
                    PatientId = 999,
                    PatientName = "Test Patient",
                    PatientAge = 30,
                    MobileNumber = "1234567890",
                    Email = "test@example.com", // Replace with your email for testing
                    DoctorName = "Dr. Test Doctor",
                    AppointmentDate = DateTime.Today.AddDays(1),
                    AppointmentTime = new TimeSpan(10, 0, 0),
                    CreatedAt = DateTime.Now,
                    Status = "Confirmed"
                };

                var result = await _emailService.SendAppointmentConfirmationAsync(testAppointment);

                if (result)
                {
                    return Content("✅ Test email sent successfully! Check your inbox.");
                }
                else
                {
                    return Content("❌ Failed to send test email. Check logs for details.");
                }
            }
            catch (Exception ex)
            {
                return Content($"💥 Error: {ex.Message}\n\nStack Trace: {ex.StackTrace}");
            }
        }
    }
}