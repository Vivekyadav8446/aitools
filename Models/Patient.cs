using System.ComponentModel;
using System.ComponentModel.DataAnnotations;

namespace aitools.Models
{
    public class Patient
    {
        [Key]
        [DisplayName("ID")]
        public int PatientId { get; set; }

        [Required(ErrorMessage = "Patient name is required")]
        [MaxLength(100, ErrorMessage = "Name cannot exceed 100 characters")]
        [DisplayName("Full Name")]
        public string PatientName { get; set; }

        [Required(ErrorMessage = "Age is required")]
        [Range(1, 150, ErrorMessage = "Age must be between 1 and 150")]
        [DisplayName("Age")]
        public int PatientAge { get; set; }

        [Required(ErrorMessage = "Mobile number is required")]
        [RegularExpression(@"^[0-9]{10}$", ErrorMessage = "Mobile number must be 10 digits")]
        [DisplayName("Mobile Number")]
        public string MobileNumber { get; set; }

        [Required(ErrorMessage = "Email address is required")]
        [EmailAddress(ErrorMessage = "Invalid email address format")]
        [DisplayName("Email Address")]
        public string Email { get; set; }

        [Required(ErrorMessage = "Appointment date is required")]
        [DataType(DataType.Date)]
        [DisplayName("Appointment Date")]
        public DateTime AppointmentDate { get; set; } = DateTime.Today;

        [Required(ErrorMessage = "Appointment time is required")]
        [DataType(DataType.Time)]
        [DisplayName("Appointment Time")]
        public TimeSpan AppointmentTime { get; set; } = new TimeSpan(9, 0, 0);
    }
}