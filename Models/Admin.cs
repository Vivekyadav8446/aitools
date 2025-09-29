using System.ComponentModel.DataAnnotations;

namespace aitools.Models
{
    public class Admin
    {
        [Key]
        public int AdminId { get; set; }

        [Required]
        [Display(Name = "Username")]
        public string Username { get; set; } = string.Empty;

        [Required]
        [Display(Name = "Password")]
        [DataType(DataType.Password)]
        public string Password { get; set; } = string.Empty;
    }
}