using System.ComponentModel;
using System.ComponentModel.DataAnnotations;

namespace aitools.Models
{
    public class Doctor
    {
        [Key]
        public int DoctorId { get; set; }

        [Required]
        [DisplayName("Doctor Name")]
        [MaxLength(100)]
        public string DoctorName { get; set; } = string.Empty;

        [Required]
        [DisplayName("Specialization")]
        [MaxLength(100)]
        public string Specialization { get; set; } = string.Empty;

        [DisplayName("Available Today")]
        public bool IsAvailableToday { get; set; } = true;

        [DisplayName("Available From")]
        [DataType(DataType.Time)]
        public TimeSpan AvailableFrom { get; set; } = new TimeSpan(9, 0, 0);

        [DisplayName("Available To")]
        [DataType(DataType.Time)]
        public TimeSpan AvailableTo { get; set; } = new TimeSpan(17, 0, 0);

        [DisplayName("Max Appointments Per Day")]
        public int MaxAppointments { get; set; } = 10;

        [DisplayName("Today's Appointments")]
        public int TodaysAppointments { get; set; } = 0;

        [DisplayName("Last Updated")]
        public DateTime LastUpdated { get; set; } = DateTime.Now;

        [DisplayName("Slots Available Today")]
        public int SlotsAvailable => IsAvailableToday ? MaxAppointments - TodaysAppointments : 0;

        [DisplayName("Status")]
        public string Status
        {
            get
            {
                if (!IsAvailableToday) return "Not Available";
                if (SlotsAvailable <= 0) return "Fully Booked";
                return "Available";
            }
        }
    }
}