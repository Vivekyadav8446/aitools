using Microsoft.EntityFrameworkCore;
using aitools.Models;

namespace aitools.Data
{
    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options)
        {
        }

        public DbSet<Patient> Patients { get; set; }
        public DbSet<Admin> Admins { get; set; }
        public DbSet<ChatAppointment> ChatAppointments { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            // Configure Patient entity
            modelBuilder.Entity<Patient>(entity =>
            {
                entity.HasKey(p => p.PatientId);
                entity.Property(p => p.PatientName).IsRequired().HasMaxLength(100);
                entity.Property(p => p.PatientAge).IsRequired();
                entity.Property(p => p.MobileNumber).IsRequired().HasMaxLength(10);
                entity.Property(p => p.Email).IsRequired();
                entity.Property(p => p.AppointmentDate).IsRequired();
                entity.Property(p => p.AppointmentTime).IsRequired().HasMaxLength(5);
            });

            // Seed admin data
            modelBuilder.Entity<Admin>().HasData(
                new Admin { AdminId = 1, Username = "admin", Password = "admin123" }
            );
        }
    }
}