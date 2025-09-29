using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using aitools.Models;
using aitools.Data;
using System.Text.Json;

namespace aitools.Controllers
{
    public class ChatController : Controller
    {
        private readonly AppDbContext _context;

        public ChatController(AppDbContext context)
        {
            _context = context;
        }

        public IActionResult Index()
        {
            HttpContext.Session.SetString("ChatStep", "Welcome");
            HttpContext.Session.Remove("ChatData");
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

            switch (step)
            {
                case "Welcome":
                    response = "Hello! 👋 Welcome to our Medical Clinic. What's your name?";
                    nextStep = "GetName";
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
                        response = "Thanks! When would you like to schedule your appointment? (Please enter date as YYYY-MM-DD)";
                        nextStep = "GetDate";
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
                        response = "Great! What time would you prefer? (Please enter time as HH:MM, e.g., 14:30 for 2:30 PM)";
                        nextStep = "GetTime";
                    }
                    else
                    {
                        response = "Please enter a valid future date (YYYY-MM-DD format).";
                    }
                    break;

                case "GetTime":
                    if (TimeSpan.TryParse(message, out TimeSpan time))
                    {
                        chatData["AppointmentTime"] = time.ToString();

                        var appointment = new Patient
                        {
                            PatientName = chatData["PatientName"],
                            PatientAge = int.Parse(chatData["PatientAge"]),
                            MobileNumber = chatData["MobileNumber"],
                            Email = chatData["Email"],
                            AppointmentDate = DateTime.Parse(chatData["AppointmentDate"]),
                            AppointmentTime = time,
                           
                        };

                        _context.Patients.Add(appointment);
                        await _context.SaveChangesAsync();

                        response = $"✅ Appointment confirmed! 🎉\n\n" +
                                  $"Name: {appointment.PatientName}\n" +
                                  $"Age: {appointment.PatientAge}\n" +
                                  $"Mobile: {appointment.MobileNumber}\n" +
                                  $"Email: {appointment.Email}\n" +
                                  $"Date: {appointment.AppointmentDate:MMMM dd, yyyy}\n" +
                                  $"Time: {DateTime.Today.Add(appointment.AppointmentTime):hh:mm tt}\n\n" +
                                  $"Thank you for booking with us!";
                        nextStep = "Complete";
                    }
                    else
                    {
                        response = "Please enter a valid time (HH:MM format).";
                    }
                    break;

                case "Complete":
                    response = "Your appointment is already booked. Would you like to book another appointment? (yes/no)";
                    nextStep = "Restart";
                    break;

                case "Restart":
                    if (message?.ToLower() == "yes")
                    {
                        HttpContext.Session.Remove("ChatData");
                        response = "Great! Let's start over. What's your name?";
                        nextStep = "GetName";
                    }
                    else
                    {
                        response = "Thank you for using our service! Have a great day! 👋";
                        nextStep = "End";
                    }
                    break;

                default:
                    response = "Hello! 👋 Welcome to our Medical Clinic. What's your name?";
                    nextStep = "GetName";
                    break;
            }

            HttpContext.Session.SetString("ChatData", JsonSerializer.Serialize(chatData));
            HttpContext.Session.SetString("ChatStep", nextStep);

            return Json(new { response, step = nextStep });
        }
    }
}