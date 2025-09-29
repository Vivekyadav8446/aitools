using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using aitools.Models;
using aitools.Data;
using aitools.Services;
using System.Text.Json;
using Microsoft.Extensions.Logging;

namespace aitools.Controllers
{
    public class ChatController : Controller
    {
        private readonly AppDbContext _context;
        private readonly IEmailService _emailService;
        private readonly ILogger<ChatController> _logger;

        public ChatController(AppDbContext context, IEmailService emailService, ILogger<ChatController> logger)
        {
            _context = context;
            _emailService = emailService;
            _logger = logger;
        }

        public async Task<IActionResult> Index()
        {
            HttpContext.Session.SetString("ChatStep", "Welcome");
            HttpContext.Session.Remove("ChatData");

            var availableDoctors = await _context.Doctors
                .Where(d => d.IsAvailableToday)
                .ToListAsync();

            ViewBag.AvailableDoctors = availableDoctors;
            return View();
        }

        [HttpPost]
        public async Task<IActionResult> ProcessMessage(string message)
        {
            var step = HttpContext.Session.GetString("ChatStep") ?? "Welcome";
            var chatDataJson = HttpContext.Session.GetString("ChatData");
            var chatData = chatDataJson != null ?
                JsonSerializer.Deserialize<Dictionary<string, string>>(chatDataJson) :
                new Dictionary<string, string>();

            string response = "";
            string nextStep = step;
            string inputType = "text";
            object additionalData = null;

            try
            {
                switch (step)
                {
                    case "Welcome":
                        response = "👋 Hello! Welcome to our Medical Clinic!\n\n" +
                                   "Please choose an option:\n" +
                                     "1. 📅 Book an appointment\n" +
                                           "2. ℹ️ Get information\n" +
                                           "3. 📞 Contact us";


                        nextStep = "MainMenu";
                        break;

                    case "MainMenu":
                        switch (message?.Trim())
                        {
                            case "1":
                                var allDoctors = await _context.Doctors.ToListAsync();
                                var today = DateTime.Today;

                                foreach (var doctor in allDoctors)
                                {
                                    var appointmentsCount = await _context.Patients
                                        .Where(p => p.DoctorName == doctor.DoctorName &&
                                                   p.AppointmentDate.Date == today &&
                                                   p.Status != "Cancelled")
                                        .CountAsync();

                                    doctor.TodaysAppointments = appointmentsCount;
                                }
                                await _context.SaveChangesAsync();

                                var availableDoctors = allDoctors
                                    .Where(d => d.IsAvailableToday && d.TodaysAppointments < d.MaxAppointments)
                                    .ToList();

                                if (!availableDoctors.Any())
                                {
                                    response = "😔 Sorry, no doctors have available slots right now. Please try again tomorrow or contact us for emergency services.";
                                    nextStep = "End";
                                }
                                else
                                {
                                    response = "We have the following doctors with available slots today:\n";
                                    foreach (var doctor in availableDoctors)
                                    {
                                        var slotsLeft = doctor.MaxAppointments - doctor.TodaysAppointments;
                                        response += $"\n• {doctor.DoctorName} ({doctor.Specialization}) - {slotsLeft} slots available";
                                    }
                                    response += "\n\nPlease type the doctor's name to choose:";
                                    nextStep = "ChooseDoctor";
                                    additionalData = availableDoctors;
                                }
                                break;

                            case "2":
                                response = "ℹ️ Information:\n\n" +
                                           "Welcome to City Medical Clinic. We provide expert medical services with highly qualified doctors.\n\n" +
                                           "You can book appointments online and receive instant confirmation via email.";
                                nextStep = "MainMenu";
                                break;

                            case "3":
                                response = "📞 Contact Information:\n\n" +
                                           "City Medical Clinic\n" +
                                           "123 Health Street, Medical City, MC 12345\n" +
                                           "☎️ (555) 123-4567\n" +
                                           "✉️ cityclinic@example.com";
                                nextStep = "MainMenu";
                                break;

                            default:
                                response = "❌ Wrong choice. Please select again:\n\n" +
                                           "1. 📅 Book an appointment\n" +
                                           "2. ℹ️ Get information\n" +
                                           "3. 📞 Contact us";
                                nextStep = "MainMenu";
                                break;
                        }
                        break;

                    case "ChooseDoctor":
                        var doctorsList = await _context.Doctors.ToListAsync();
                        var todayDate = DateTime.Today;

                        foreach (var doc in doctorsList)
                        {
                            var appointmentsCount = await _context.Patients
                                .Where(p => p.DoctorName == doc.DoctorName &&
                                           p.AppointmentDate.Date == todayDate &&
                                           p.Status != "Cancelled")
                                .CountAsync();

                            doc.TodaysAppointments = appointmentsCount;
                        }
                        await _context.SaveChangesAsync();

                        var cleanMessage = message?.Trim() ?? "";
                        var selectedDoctor = doctorsList.FirstOrDefault(d =>
                            d.DoctorName.Equals(cleanMessage, StringComparison.OrdinalIgnoreCase)) ??
                            doctorsList.FirstOrDefault(d =>
                                d.DoctorName.IndexOf(cleanMessage, StringComparison.OrdinalIgnoreCase) >= 0);

                        if (selectedDoctor == null && !cleanMessage.StartsWith("Dr.", StringComparison.OrdinalIgnoreCase))
                        {
                            var drMessage = "Dr. " + cleanMessage;
                            selectedDoctor = doctorsList.FirstOrDefault(d =>
                                d.DoctorName.Equals(drMessage, StringComparison.OrdinalIgnoreCase));
                        }

                        if (selectedDoctor != null)
                        {
                            if (!selectedDoctor.IsAvailableToday)
                            {
                                response = $"😔 Sorry, {selectedDoctor.DoctorName} is not available today.\n\nPlease choose another doctor.";
                                nextStep = "ChooseDoctor";
                            }
                            else if (selectedDoctor.TodaysAppointments >= selectedDoctor.MaxAppointments)
                            {
                                response = $"😔 Sorry, {selectedDoctor.DoctorName} is fully booked today.\n\nPlease choose another doctor.";
                                nextStep = "ChooseDoctor";
                            }
                            else
                            {
                                chatData["DoctorName"] = selectedDoctor.DoctorName;
                                var slotsLeft = selectedDoctor.MaxAppointments - selectedDoctor.TodaysAppointments;

                                response = $"Great! You've chosen {selectedDoctor.DoctorName} ({selectedDoctor.Specialization}).\n\n" +
                                          $"Available timings: {selectedDoctor.AvailableFrom:hh\\:mm} to {selectedDoctor.AvailableTo:hh\\:mm}\n" +
                                          $"Slots available: {slotsLeft}\n\nWhat's your full name?";
                                nextStep = "GetName";
                            }
                        }
                        else
                        {
                            response = "I didn't recognize that doctor name. Please try again.";
                            nextStep = "ChooseDoctor";
                        }
                        break;

                    case "GetName":
                        if (!string.IsNullOrEmpty(message))
                        {
                            chatData["PatientName"] = message.Trim();
                            response = $"Nice to meet you, {message}! How old are you?";
                            nextStep = "GetAge";
                        }
                        else
                        {
                            response = "Please tell me your name.";
                        }
                        break;

                    case "GetAge":
                        if (int.TryParse(message, out int age) && age > 0 && age <= 150)
                        {
                            chatData["PatientAge"] = age.ToString();
                            response = "Great! What's your mobile number? (10 digits)";
                            nextStep = "GetMobile";
                        }
                        else
                        {
                            response = "Please enter a valid age (1-150).";
                        }
                        break;

                    case "GetMobile":
                        if (!string.IsNullOrEmpty(message) && message.Length == 10 && long.TryParse(message, out _))
                        {
                            chatData["MobileNumber"] = message;
                            response = "Perfect! What's your email address?";
                            nextStep = "GetEmail";
                        }
                        else
                        {
                            response = "Please enter a valid 10-digit mobile number.";
                        }
                        break;

                    case "GetEmail":
                        if (!string.IsNullOrEmpty(message) && message.Contains("@"))
                        {
                            chatData["Email"] = message;
                            response = "Thanks! When would you like to schedule your appointment?\n\nSelect a date:";
                            nextStep = "GetDate";
                            inputType = "date";
                        }
                        else
                        {
                            response = "Please enter a valid email address.";
                        }
                        break;

                    case "GetDate":
                        if (DateTime.TryParse(message, out DateTime date) && date >= DateTime.Today)
                        {
                            chatData["AppointmentDate"] = date.ToString("yyyy-MM-dd");
                            response = "Great! What time would you prefer?\n\nSelect a time:";
                            nextStep = "GetTime";
                            inputType = "time";
                        }
                        else
                        {
                            response = "Please enter a valid future date (YYYY-MM-DD).";
                        }
                        break;

                    case "GetTime":
                        if (TimeSpan.TryParse(message, out TimeSpan time))
                        {
                            var doctorName = chatData["DoctorName"];
                            var appointmentDate = DateTime.Parse(chatData["AppointmentDate"]);
                            var doctor = await _context.Doctors
                                .FirstOrDefaultAsync(d => d.DoctorName == doctorName && d.IsAvailableToday);

                            if (doctor != null && time >= doctor.AvailableFrom && time <= doctor.AvailableTo)
                            {
                                chatData["AppointmentTime"] = time.ToString();

                                var appointment = new Patient
                                {
                                    PatientName = chatData["PatientName"],
                                    PatientAge = int.Parse(chatData["PatientAge"]),
                                    MobileNumber = chatData["MobileNumber"],
                                    Email = chatData["Email"],
                                    DoctorName = chatData["DoctorName"],
                                    AppointmentDate = DateTime.Parse(chatData["AppointmentDate"]),
                                    AppointmentTime = time,
                                    CreatedAt = DateTime.Now,
                                    Status = "Confirmed"
                                };

                                _context.Patients.Add(appointment);
                                await _context.SaveChangesAsync();

                                // Send email
                                try
                                {
                                    var success = await _emailService.SendAppointmentConfirmationAsync(appointment);
                                    if (!success)
                                    {
                                        _logger.LogWarning("Failed to send email for appointment {AppointmentId}", appointment.PatientId);
                                    }
                                }
                                catch (Exception ex)
                                {
                                    _logger.LogError(ex, "Error sending email for appointment {AppointmentId}", appointment.PatientId);
                                }

                                response = $"✅ Appointment confirmed! 🎉\n\n" +
                                          $"📋 Details:\n" +
                                          $"• Doctor: {appointment.DoctorName}\n" +
                                          $"• Name: {appointment.PatientName}\n" +
                                          $"• Age: {appointment.PatientAge}\n" +
                                          $"• Mobile: {appointment.MobileNumber}\n" +
                                          $"• Email: {appointment.Email}\n" +
                                          $"• Date: {appointment.AppointmentDate:MMMM dd, yyyy}\n" +
                                          $"• Time: {DateTime.Today.Add(appointment.AppointmentTime):hh:mm tt}\n\n" +
                                          $"A confirmation email has been sent.\n\n" +
                                          $"Would you like to book another appointment? (yes/no)";
                                nextStep = "Complete";
                            }
                            else
                            {
                                response = $"Sorry, {doctorName} is not available at that time.\nAvailable: {doctor.AvailableFrom:hh\\:mm} to {doctor.AvailableTo:hh\\:mm}";
                            }
                        }
                        else
                        {
                            response = "Please enter a valid time (HH:MM).";
                        }
                        break;

                    case "Complete":
                        if (message?.ToLower() == "yes")
                        {
                            HttpContext.Session.Remove("ChatData");
                            response = "Great! Let's start over.\n\n" +
                                       "1. 📅 Book an appointment\n" +
                                       "2. ℹ️ Get information\n" +
                                       "3. 📞 Contact us";
                            nextStep = "MainMenu";
                        }
                        else
                        {
                            response = "✅ Thank you for using our service! Have a great day! 👋\n\nType 'start' to begin again.";
                            nextStep = "End";
                        }
                        break;

                    case "End":
                        if (message?.ToLower() == "start")
                        {
                            HttpContext.Session.Remove("ChatData");
                            response = "👋 Welcome back!\n\n" +
                                       "1. 📅 Book an appointment\n" +
                                       "2. ℹ️ Get information\n" +
                                       "3. 📞 Contact us";
                            nextStep = "MainMenu";
                        }
                        else
                        {
                            response = "Type 'start' to begin again.";
                        }
                        break;
                }
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error processing chat message");
                response = "Sorry, something went wrong. Please try again.";
                nextStep = "Welcome";
            }

            HttpContext.Session.SetString("ChatData", JsonSerializer.Serialize(chatData));
            HttpContext.Session.SetString("ChatStep", nextStep);

            return Json(new { response, step = nextStep, inputType, additionalData });
        }

        [HttpGet]
        public async Task<IActionResult> GetAvailableDoctors()
        {
            var today = DateTime.Today;
            var doctors = await _context.Doctors.ToListAsync();

            foreach (var doctor in doctors)
            {
                var appointmentsCount = await _context.Patients
                    .Where(p => p.DoctorName == doctor.DoctorName &&
                               p.AppointmentDate.Date == today &&
                               p.Status != "Cancelled")
                    .CountAsync();

                doctor.TodaysAppointments = appointmentsCount;
            }
            await _context.SaveChangesAsync();

            var availableDoctors = doctors
                .Where(d => d.IsAvailableToday && d.TodaysAppointments < d.MaxAppointments)
                .Select(d => new
                {
                    d.DoctorName,
                    d.Specialization,
                    AvailableSlots = d.MaxAppointments - d.TodaysAppointments,
                    AvailableFrom = d.AvailableFrom.ToString(@"hh\\:mm"),
                    AvailableTo = d.AvailableTo.ToString(@"hh\\:mm")
                })
                .ToList();

            return Json(availableDoctors);
        }

        [HttpGet]
        public async Task<IActionResult> CheckDoctorAvailability(string doctorName, DateTime date)
        {
            var doctor = await _context.Doctors
                .FirstOrDefaultAsync(d => d.DoctorName == doctorName);

            if (doctor == null)
            {
                return Json(new { available = false, message = "Doctor not found" });
            }

            if (!doctor.IsAvailableToday && date.Date == DateTime.Today.Date)
            {
                return Json(new { available = false, message = "Doctor not available today" });
            }

            var appointmentsCount = await _context.Patients
                .Where(p => p.DoctorName == doctorName &&
                           p.AppointmentDate.Date == date.Date &&
                           p.Status != "Cancelled")
                .CountAsync();

            var slotsLeft = doctor.MaxAppointments - appointmentsCount;

            return Json(new
            {
                available = slotsLeft > 0,
                slotsLeft,
                availableFrom = doctor.AvailableFrom.ToString(@"hh\\:mm"),
                availableTo = doctor.AvailableTo.ToString(@"hh\\:mm"),
                message = slotsLeft > 0 ?
                    $"{slotsLeft} slot{(slotsLeft > 1 ? "s" : "")} available" :
                    "Fully booked"
            });
        }

        [HttpGet]
        public IActionResult ResetChat()
        {
            HttpContext.Session.Remove("ChatData");
            HttpContext.Session.SetString("ChatStep", "Welcome");
            return RedirectToAction("Index");
        }
    }
}
