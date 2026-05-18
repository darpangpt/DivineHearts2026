using System.ComponentModel.DataAnnotations;

namespace TestWebApp.Models
{
    public class WorkshopCategory
    {
        public int Id { get; set; }

        [Required]
        [MaxLength(100)]
        public string Name { get; set; } = string.Empty;

        [MaxLength(300)]
        public string? Description { get; set; }

        public int DisplayOrder { get; set; } = 0;

        public ICollection<Workshop> Workshops { get; set; } = new List<Workshop>();
    }
}
