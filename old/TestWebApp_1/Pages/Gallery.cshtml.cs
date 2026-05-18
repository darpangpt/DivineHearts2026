using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using TestWebApp.Data;
using TestWebApp.Models;

namespace TestWebApp.Pages
{
    public class GalleryModel : PageModel
    {
        private readonly ApplicationDbContext _context;

        public GalleryModel(ApplicationDbContext context)
        {
            _context = context;
        }

        public List<GalleryItem> GalleryItems { get; set; } = new();

        public async Task OnGetAsync()
        {
            GalleryItems = await _context.GalleryItems
                .OrderByDescending(g => g.UploadedDate)
                .ToListAsync();
        }
    }
}
