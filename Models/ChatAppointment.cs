using System.ComponentModel.DataAnnotations;

namespace aitools.Models
{
    public class ChatAppointment
    {
        [Key]
        public int ChatId { get; set; }

        [Required]
        [MaxLength(100)]
        public string PatientName { get; set; }

        [Required]
        public int PatientAge { get; set; }

        [Required]
        [RegularExpression(@"^[0-9]{10}$")]
        public string MobileNumber { get; set; }

        [Required]
        [EmailAddress]
        public string Email { get; set; }

        [Required]
        public DateTime AppointmentDate { get; set; }

        [Required]
        public TimeSpan AppointmentTime { get; set; }

        public DateTime CreatedAt { get; set; } = DateTime.Now;
    }
}