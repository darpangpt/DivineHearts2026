using System.ComponentModel.DataAnnotations;

namespace TestWebApp.Models
{
    public class Registration
    {
        public int Id { get; set; }

        [Required]
        [MaxLength(200)]
        public string FullName { get; set; } = string.Empty;

        [EmailAddress]
        [MaxLength(200)]
        public string? Email { get; set; }

        [Required]
        [Phone]
        [MaxLength(50)]
        public string PhoneNumber { get; set; } = string.Empty;

        [Required]
        [MaxLength(200)]
        public string SelectedCourse { get; set; } = string.Empty;

        [Required]
        [MaxLength(50)]
        public string ExperienceLevel { get; set; } = string.Empty;

        [MaxLength(1000)]
        public string? Comments { get; set; }

        [Range(1, 120)]
        public int? Age { get; set; }

        [MaxLength(200)]
        public string? Location { get; set; }

        [Required]
        public string Gender { get; set; } = string.Empty;

        [MaxLength(300)]
        public string? ReferrerNameAndLocation { get; set; }

        [MaxLength(100)]
        public string? Country { get; set; }

        public DateTime RegistrationDate { get; set; } = DateTime.Now;
    }
}
