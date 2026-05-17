using System.ComponentModel.DataAnnotations;

namespace TestWebApp.Models
{
    public class GalleryItem
    {
        public int Id { get; set; }

        [Required]
        [MaxLength(200)]
        public string Title { get; set; } = string.Empty;

        [MaxLength(500)]
        public string? Description { get; set; }

        [Required]
        [MaxLength(500)]
        public string ImagePath { get; set; } = string.Empty;

        [MaxLength(100)]
        public string? Category { get; set; }

        public DateTime UploadedDate { get; set; } = DateTime.Now;
    }
}
