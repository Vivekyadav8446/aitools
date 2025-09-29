using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using aitools.Models;
using aitools.Data;
using aitools.Services;

namespace aitools.Controllers
{
    public class AdminController : Controller
    {
        private readonly AppDbContext _context;
        private readonly PdfService _pdfService;
        private readonly IConfiguration _configuration;

        public AdminController(AppDbContext context, PdfService pdfService, IConfiguration configuration)
        {
            _context = context;
            _pdfService = pdfService;
            _configuration = configuration;
        }

        public IActionResult Login()
        {
            return View();
        }

        [HttpPost]
        public async Task<IActionResult> Login(string username, string password)
        {
            var admin = await _context.Admins
                .FirstOrDefaultAsync(a => a.Username == username && a.Password == password);

            if (admin != null)
            {
                HttpContext.Session.SetString("IsAdminLoggedIn", "true");
                return RedirectToAction("Dashboard");
            }

            ViewBag.Error = "Invalid username or password";
            return View();
        }

        public IActionResult Dashboard()
        {
            if (HttpContext.Session.GetString("IsAdminLoggedIn") != "true")
            {
                return RedirectToAction("Login");
            }
            return View();
        }

        public async Task<IActionResult> ManageDoctors()
        {
            if (HttpContext.Session.GetString("IsAdminLoggedIn") != "true")
            {
                return RedirectToAction("Login");
            }

            var doctors = await _context.Doctors.ToListAsync();
            return View(doctors);
        }

        [HttpPost]
        public async Task<IActionResult> ToggleAvailability(int id)
        {
            if (HttpContext.Session.GetString("IsAdminLoggedIn") != "true")
            {
                return RedirectToAction("Login");
            }

            var doctor = await _context.Doctors.FindAsync(id);
            if (doctor != null)
            {
                doctor.IsAvailableToday = !doctor.IsAvailableToday;
                doctor.LastUpdated = DateTime.Now;
                _context.Update(doctor);
                await _context.SaveChangesAsync();
            }

            return RedirectToAction("ManageDoctors");
        }

        [HttpPost]
        public async Task<IActionResult> UpdateDoctor(int id, string doctorName, string specialization,
            bool isAvailableToday, TimeSpan availableFrom, TimeSpan availableTo, int maxAppointments)
        {
            if (HttpContext.Session.GetString("IsAdminLoggedIn") != "true")
            {
                return RedirectToAction("Login");
            }

            var doctor = await _context.Doctors.FindAsync(id);
            if (doctor != null)
            {
                doctor.DoctorName = doctorName;
                doctor.Specialization = specialization;
                doctor.IsAvailableToday = isAvailableToday;
                doctor.AvailableFrom = availableFrom;
                doctor.AvailableTo = availableTo;
                doctor.MaxAppointments = maxAppointments;
                doctor.LastUpdated = DateTime.Now;

                _context.Update(doctor);
                await _context.SaveChangesAsync();
            }

            return RedirectToAction("ManageDoctors");
        }

        [HttpPost]
        public async Task<IActionResult> CreateDoctor(string doctorName, string specialization,
            TimeSpan availableFrom, TimeSpan availableTo, int maxAppointments, bool isAvailableToday)
        {
            if (HttpContext.Session.GetString("IsAdminLoggedIn") != "true")
            {
                return RedirectToAction("Login");
            }

            var doctor = new Doctor
            {
                DoctorName = doctorName,
                Specialization = specialization,
                AvailableFrom = availableFrom,
                AvailableTo = availableTo,
                MaxAppointments = maxAppointments,
                IsAvailableToday = isAvailableToday,
                TodaysAppointments = 0,
                LastUpdated = DateTime.Now
            };

            _context.Doctors.Add(doctor);
            await _context.SaveChangesAsync();

            return RedirectToAction("ManageDoctors");
        }

        [HttpPost]
        public async Task<IActionResult> DeleteDoctor(int id)
        {
            if (HttpContext.Session.GetString("IsAdminLoggedIn") != "true")
            {
                return RedirectToAction("Login");
            }

            var doctor = await _context.Doctors.FindAsync(id);
            if (doctor != null)
            {
                _context.Doctors.Remove(doctor);
                await _context.SaveChangesAsync();
            }

            return RedirectToAction("ManageDoctors");
        }

        [HttpPost]
        public async Task<IActionResult> ResetDailyAppointments(int id)
        {
            if (HttpContext.Session.GetString("IsAdminLoggedIn") != "true")
            {
                return RedirectToAction("Login");
            }

            var doctor = await _context.Doctors.FindAsync(id);
            if (doctor != null)
            {
                doctor.TodaysAppointments = 0;
                doctor.LastUpdated = DateTime.Now;
                _context.Update(doctor);
                await _context.SaveChangesAsync();
            }

            return RedirectToAction("ManageDoctors");
        }

        [HttpGet]
        public async Task<IActionResult> Appointments(string doctorFilter = "")
        {
            if (HttpContext.Session.GetString("IsAdminLoggedIn") != "true")
            {
                return RedirectToAction("Login");
            }

            IQueryable<Patient> appointmentsQuery = _context.Patients;

            if (!string.IsNullOrEmpty(doctorFilter))
            {
                appointmentsQuery = appointmentsQuery.Where(p => p.DoctorName.Contains(doctorFilter));
            }

            // Get data without TimeSpan ordering first
            var appointments = await appointmentsQuery.ToListAsync();

            // Order on client side to avoid SQLite TimeSpan issue
            appointments = appointments
                .OrderByDescending(p => p.AppointmentDate)
                .ThenBy(p => p.AppointmentTime)
                .ToList();

            var doctors = await _context.Patients
                .Select(p => p.DoctorName)
                .Distinct()
                .OrderBy(d => d)
                .ToListAsync();

            ViewBag.Doctors = doctors;
            ViewBag.CurrentFilter = doctorFilter;

            return View(appointments);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> EditAppointment(int id, Patient appointment)
        {
            if (HttpContext.Session.GetString("IsAdminLoggedIn") != "true")
            {
                return RedirectToAction("Login");
            }

            if (id != appointment.PatientId)
            {
                return NotFound();
            }

            // Get the existing appointment from database
            var existingAppointment = await _context.Patients.FindAsync(id);
            if (existingAppointment == null)
            {
                return NotFound();
            }

            if (ModelState.IsValid)
            {
                try
                {
                    // Update only the medical fields and status
                    existingAppointment.BloodPressure = appointment.BloodPressure;
                    existingAppointment.Temperature = appointment.Temperature;
                    existingAppointment.BloodSugar = appointment.BloodSugar;
                    existingAppointment.Weight = appointment.Weight;
                    existingAppointment.MedicalNotes = appointment.MedicalNotes;
                    existingAppointment.Status = appointment.Status;
                    existingAppointment.LastUpdatedBy = "Admin"; // You can get from session
                    existingAppointment.LastUpdateTime = DateTime.Now;

                    _context.Update(existingAppointment);
                    await _context.SaveChangesAsync();

                    TempData["SuccessMessage"] = "Medical details updated successfully!";
                    return RedirectToAction("Appointments");
                }
                catch (DbUpdateConcurrencyException)
                {
                    if (!PatientExists(appointment.PatientId))
                    {
                        return NotFound();
                    }
                    else
                    {
                        throw;
                    }
                }
            }

            // If we got here, something failed - redisplay form
            ViewBag.Doctors = await _context.Doctors
                .Select(d => d.DoctorName)
                .Distinct()
                .OrderBy(d => d)
                .ToListAsync();

            return View(existingAppointment);
        }

        [HttpPost]
        public IActionResult FilterAppointments(string doctorFilter)
        {
            return RedirectToAction("Appointments", new { doctorFilter = doctorFilter });
        }

        [HttpGet]
        public async Task<IActionResult> DownloadAppointmentPdf(int id)
        {
            if (HttpContext.Session.GetString("IsAdminLoggedIn") != "true")
            {
                return RedirectToAction("Login");
            }

            var appointment = await _context.Patients.FindAsync(id);
            if (appointment == null)
            {
                return NotFound();
            }

            var hospitalName = _configuration["HospitalInfo:Name"] ?? "City Medical Clinic";
            var hospitalAddress = _configuration["HospitalInfo:Address"] ?? "123 Health Street, Medical City";
            var hospitalContact = _configuration["HospitalInfo:Contact"] ?? "(555) 123-4567";

            var pdfBytes = _pdfService.GenerateAppointmentPdf(appointment, hospitalName, hospitalAddress, hospitalContact);

            return File(pdfBytes, "application/pdf", $"Appointment-{appointment.PatientId}-{appointment.PatientName}.pdf");
        }

        [HttpGet]
        public async Task<IActionResult> DownloadAllAppointmentsPdf()
        {
            if (HttpContext.Session.GetString("IsAdminLoggedIn") != "true")
            {
                return RedirectToAction("Login");
            }

            var appointments = await _context.Patients.ToListAsync();

            // Order on client side to avoid SQLite TimeSpan issue
            appointments = appointments
                .OrderByDescending(p => p.AppointmentDate)
                .ThenBy(p => p.AppointmentTime)
                .ToList();

            var hospitalName = _configuration["HospitalInfo:Name"] ?? "City Medical Clinic";
            var hospitalAddress = _configuration["HospitalInfo:Address"] ?? "123 Health Street, Medical City";
            var hospitalContact = _configuration["HospitalInfo:Contact"] ?? "(555) 123-4567";

            var pdfBytes = _pdfService.GenerateAllAppointmentsPdf(appointments, hospitalName, hospitalAddress, hospitalContact);

            return File(pdfBytes, "application/pdf", $"All-Appointments-Report-{DateTime.Now:yyyyMMdd}.pdf");
        }

        // GET: Admin/AppointmentDetails/5
        public async Task<IActionResult> AppointmentDetails(int id)
        {
            if (HttpContext.Session.GetString("IsAdminLoggedIn") != "true")
            {
                return RedirectToAction("Login");
            }

            var appointment = await _context.Patients.FindAsync(id);
            if (appointment == null)
            {
                return NotFound();
            }

            return View(appointment);
        }

        // GET: Admin/EditAppointment/5
        public async Task<IActionResult> EditAppointment(int id)
        {
            if (HttpContext.Session.GetString("IsAdminLoggedIn") != "true")
            {
                return RedirectToAction("Login");
            }

            var appointment = await _context.Patients.FindAsync(id);
            if (appointment == null)
            {
                return NotFound();
            }

            // Get doctors for dropdown
            ViewBag.Doctors = await _context.Doctors
                .Select(d => d.DoctorName)
                .Distinct()
                .OrderBy(d => d)
                .ToListAsync();

            return View(appointment);
        }

        // GET: Admin/DeleteAppointment/5
        public async Task<IActionResult> DeleteAppointment(int id)
        {
            if (HttpContext.Session.GetString("IsAdminLoggedIn") != "true")
            {
                return RedirectToAction("Login");
            }

            var appointment = await _context.Patients.FindAsync(id);
            if (appointment == null)
            {
                return NotFound();
            }

            return View(appointment);
        }

        // POST: Admin/DeleteAppointment/5
        [HttpPost, ActionName("DeleteAppointment")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteAppointmentConfirmed(int id)
        {
            if (HttpContext.Session.GetString("IsAdminLoggedIn") != "true")
            {
                return RedirectToAction("Login");
            }

            var appointment = await _context.Patients.FindAsync(id);
            if (appointment != null)
            {
                _context.Patients.Remove(appointment);
                await _context.SaveChangesAsync();

                TempData["SuccessMessage"] = "Appointment deleted successfully!";
            }

            return RedirectToAction("Appointments");
        }

        [HttpGet]
        public async Task<IActionResult> DownloadDoctorAppointmentsPdf(string doctorName)
        {
            if (HttpContext.Session.GetString("IsAdminLoggedIn") != "true")
            {
                return RedirectToAction("Login");
            }

            var appointments = await _context.Patients
                .Where(p => p.DoctorName == doctorName)
                .ToListAsync();

            // Order on client side to avoid SQLite TimeSpan issue
            appointments = appointments
                .OrderByDescending(p => p.AppointmentDate)
                .ThenBy(p => p.AppointmentTime)
                .ToList();

            var hospitalName = _configuration["HospitalInfo:Name"] ?? "City Medical Clinic";
            var hospitalAddress = _configuration["HospitalInfo:Address"] ?? "123 Health Street, Medical City";
            var hospitalContact = _configuration["HospitalInfo:Contact"] ?? "(555) 123-4567";

            var pdfBytes = _pdfService.GenerateAllAppointmentsPdf(appointments, hospitalName, hospitalAddress, hospitalContact);

            return File(pdfBytes, "application/pdf", $"{doctorName.Replace(" ", "-")}-Appointments-{DateTime.Now:yyyyMMdd}.pdf");
        }

        public IActionResult Logout()
        {
            HttpContext.Session.Remove("IsAdminLoggedIn");
            return RedirectToAction("Login");
        }

        private bool PatientExists(int id)
        {
            return _context.Patients.Any(e => e.PatientId == id);
        }
    }
}