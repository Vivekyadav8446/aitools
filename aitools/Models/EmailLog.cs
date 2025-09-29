using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace aitools.Models
{
    public class EmailLog
    {
        [Key]
        public int EmailLogId { get; set; }

        [Required]
        public int PatientId { get; set; }

        [Required]
        [EmailAddress]
        [MaxLength(150)]
        public string ToEmail { get; set; } = string.Empty;

        [Required]
        [MaxLength(200)]
        public string Subject { get; set; } = string.Empty;

        [Column(TypeName = "text")]
        public string? Body { get; set; }

        [Required]
        [MaxLength(20)]
        public string Status { get; set; } = "Pending"; // Pending, Sent, Failed

        [MaxLength(500)]
        public string? ErrorMessage { get; set; }

        public int AttemptCount { get; set; } = 0;

        public DateTime CreatedAt { get; set; } = DateTime.Now;

        public DateTime? SentAt { get; set; }

        [MaxLength(50)]
        public string? SmtpServer { get; set; }

        public int? SmtpPort { get; set; }

        // Navigation property
        [ForeignKey("PatientId")]
        public Patient? Patient { get; set; }
    }
}