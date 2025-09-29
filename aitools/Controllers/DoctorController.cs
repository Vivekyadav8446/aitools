using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using aitools.Models;
using aitools.Data;

namespace aitools.Controllers
{
    public class DoctorController : Controller
    {
        private readonly AppDbContext _context;

        public DoctorController(AppDbContext context)
        {
            _context = context;
        }

        public async Task<IActionResult> Index()
        {
            var doctors = await _context.Doctors.ToListAsync();
            var today = DateTime.Today;

            foreach (var doctor in doctors)
            {
                // Count appointments for each doctor individually
                var appointmentsCount = await _context.Patients
                    .Where(p => p.DoctorName == doctor.DoctorName &&
                               p.AppointmentDate.Date == today &&
                               p.Status != "Cancelled")
                    .CountAsync();

                // Only update if different to avoid unnecessary database calls
                if (doctor.TodaysAppointments != appointmentsCount)
                {
                    doctor.TodaysAppointments = appointmentsCount;
                    doctor.LastUpdated = DateTime.Now;
                    _context.Update(doctor);
                }
            }

            await _context.SaveChangesAsync();

            return View(doctors);
        }
    

        public async Task<IActionResult> Details(int id)
        {
            var doctor = await _context.Doctors.FindAsync(id);
            if (doctor == null)
            {
                return NotFound();
            }

            // Get today's appointments count
            var today = DateTime.Today;
            var appointmentsCount = await _context.Patients
                .Where(p => p.DoctorName == doctor.DoctorName &&
                           p.AppointmentDate.Date == today &&
                           p.Status != "Cancelled")
                .CountAsync();

            // Only update if different to avoid unnecessary database calls
            if (doctor.TodaysAppointments != appointmentsCount)
            {
                doctor.TodaysAppointments = appointmentsCount;
                doctor.LastUpdated = DateTime.Now;
                _context.Update(doctor);
                await _context.SaveChangesAsync();
            }

            return View(doctor);
        }
    }
}