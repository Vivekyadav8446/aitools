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
        public DbSet<Doctor> Doctors { get; set; }
        public DbSet<EmailLog> EmailLogs { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            // Configure Patient
            modelBuilder.Entity<Patient>(entity =>
            {
                entity.HasKey(p => p.PatientId);
                entity.Property(p => p.PatientName).IsRequired().HasMaxLength(100);
                entity.Property(p => p.PatientAge).IsRequired();
                entity.Property(p => p.MobileNumber).IsRequired().HasMaxLength(10);
                entity.Property(p => p.Email).IsRequired().HasMaxLength(255);
                entity.Property(p => p.DoctorName).IsRequired().HasMaxLength(100);
                entity.Property(p => p.AppointmentDate).IsRequired();
                entity.Property(p => p.AppointmentTime).IsRequired();
                entity.Property(p => p.CreatedAt).IsRequired();
                entity.Property(p => p.Status).HasMaxLength(50).HasDefaultValue("Confirmed");

                // Index for better performance
                entity.HasIndex(p => p.AppointmentDate);
                entity.HasIndex(p => p.DoctorName);
            });

            // Configure Doctor
            modelBuilder.Entity<Doctor>(entity =>
            {
                entity.HasKey(d => d.DoctorId);
                entity.Property(d => d.DoctorName).IsRequired().HasMaxLength(100);
                entity.Property(d => d.Specialization).IsRequired().HasMaxLength(100);
                entity.Property(d => d.IsAvailableToday).HasDefaultValue(true);
                entity.Property(d => d.AvailableFrom).IsRequired();
                entity.Property(d => d.AvailableTo).IsRequired();
                entity.Property(d => d.MaxAppointments).HasDefaultValue(10);
                entity.Property(d => d.TodaysAppointments).HasDefaultValue(0);
                entity.Property(d => d.LastUpdated).IsRequired();

                entity.HasIndex(d => d.Specialization);
            });

            // Configure Admin
            modelBuilder.Entity<Admin>(entity =>
            {
                entity.HasKey(a => a.AdminId);
                entity.Property(a => a.Username).IsRequired().HasMaxLength(50);
                entity.Property(a => a.Password).IsRequired().HasMaxLength(255);
            });

            // Configure EmailLog
            modelBuilder.Entity<EmailLog>(entity =>
            {
                entity.HasKey(e => e.EmailLogId);
                entity.Property(e => e.ToEmail).IsRequired().HasMaxLength(255);
                entity.Property(e => e.Subject).IsRequired().HasMaxLength(500);
                entity.Property(e => e.Status).IsRequired().HasMaxLength(50);
                entity.Property(e => e.CreatedAt).IsRequired();
                entity.Property(e => e.Body).HasColumnType("nvarchar(MAX)");

                // Relationship with Patient
                entity.HasOne(e => e.Patient)
                      .WithMany()
                      .HasForeignKey(e => e.PatientId)
                      .OnDelete(DeleteBehavior.Cascade);

                entity.HasIndex(e => e.CreatedAt);
                entity.HasIndex(e => e.Status);
            });

            // Seed initial data
            modelBuilder.Entity<Admin>().HasData(
                new Admin { AdminId = 1, Username = "admin", Password = "admin123" }
            );

            // Seed doctors
            var staticDateTime = new DateTime(2024, 1, 1, 0, 0, 0);

            modelBuilder.Entity<Doctor>().HasData(
                new Doctor
                {
                    DoctorId = 1,
                    DoctorName = "Dr. Smith",
                    Specialization = "Cardiology",
                    IsAvailableToday = true,
                    AvailableFrom = new TimeSpan(9, 0, 0),
                    AvailableTo = new TimeSpan(17, 0, 0),
                    MaxAppointments = 15,
                    TodaysAppointments = 0,
                    LastUpdated = staticDateTime
                },
                new Doctor
                {
                    DoctorId = 2,
                    DoctorName = "Dr. Johnson",
                    Specialization = "Pediatrics",
                    IsAvailableToday = true,
                    AvailableFrom = new TimeSpan(10, 0, 0),
                    AvailableTo = new TimeSpan(18, 0, 0),
                    MaxAppointments = 12,
                    TodaysAppointments = 0,
                    LastUpdated = staticDateTime
                },
                new Doctor
                {
                    DoctorId = 3,
                    DoctorName = "Dr. Williams",
                    Specialization = "Dermatology",
                    IsAvailableToday = true,
                    AvailableFrom = new TimeSpan(8, 0, 0),
                    AvailableTo = new TimeSpan(16, 0, 0),
                    MaxAppointments = 10,
                    TodaysAppointments = 0,
                    LastUpdated = staticDateTime
                }
            );
        }
    }
}