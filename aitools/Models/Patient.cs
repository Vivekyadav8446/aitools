using System.ComponentModel;
using System.ComponentModel.DataAnnotations;

namespace aitools.Models
{
    public class Patient
    {
        [Key]
        [DisplayName("ID")]
        public int PatientId { get; set; }

        [Required]
        [MaxLength(100)]
        [DisplayName("Full Name")]
        public string PatientName { get; set; } = string.Empty;

        [Required]
        [Range(1, 150)]
        [DisplayName("Age")]
        public int PatientAge { get; set; }

        [Required]
        [RegularExpression(@"^[0-9]{10}$")]
        [DisplayName("Mobile Number")]
        public string MobileNumber { get; set; } = string.Empty;

        [Required]
        [EmailAddress]
        [DisplayName("Email Address")]
        public string Email { get; set; } = string.Empty;

        [Required]
        [DisplayName("Doctor")]
        public string DoctorName { get; set; } = string.Empty;

        [Required]
        [DataType(DataType.Date)]
        [DisplayName("Appointment Date")]
        public DateTime AppointmentDate { get; set; } = DateTime.Today;

        [Required]
        [DataType(DataType.Time)]
        [DisplayName("Appointment Time")]
        public TimeSpan AppointmentTime { get; set; }

        public DateTime CreatedAt { get; set; } = DateTime.Now;

        [DisplayName("Status")]
        public string Status { get; set; } = "Confirmed";

        [DisplayName("Blood Pressure")]
        [MaxLength(20)]
        public string BloodPressure { get; set; } = string.Empty;

        [DisplayName("Temperature (°C)")]
        [Range(35, 42)]
        public decimal? Temperature { get; set; }

        [DisplayName("Blood Sugar (mg/dL)")]
        [Range(50, 500)]
        public decimal? BloodSugar { get; set; }

        [DisplayName("Weight (kg)")]
        [Range(20, 200)]
        public decimal? Weight { get; set; }

        [DisplayName("Medical Notes")]
        public string MedicalNotes { get; set; } = string.Empty;

        [DisplayName("Last Updated By")]
        public string LastUpdatedBy { get; set; } = string.Empty;

        [DisplayName("Last Update Time")]
        public DateTime LastUpdateTime { get; set; } = DateTime.Now;
    }
}