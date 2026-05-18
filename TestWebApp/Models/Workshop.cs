using System.ComponentModel.DataAnnotations;

namespace TestWebApp.Models
{
    public class Workshop
    {
        public int Id { get; set; }

        [Required]
        [MaxLength(200)]
        public string Title { get; set; } = string.Empty;

        [MaxLength(100)]
        public string? Tag { get; set; }

        // Category (managed from admin)
        public int? CategoryId { get; set; }
        public WorkshopCategory? Category { get; set; }

        [MaxLength(1000)]
        public string? Description { get; set; }

        public DateTime WorkshopDate { get; set; } = DateTime.Now;

        [MaxLength(50)]
        public string? Duration { get; set; }

        [MaxLength(100)]
        public string? Format { get; set; }

        [MaxLength(500)]
        public string? ImagePath { get; set; }

        public bool IsActive { get; set; } = true;

        public int DisplayOrder { get; set; } = 0;
    }
}
