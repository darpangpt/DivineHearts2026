using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using TestWebApp.Data;
using TestWebApp.Models;

namespace TestWebApp.Pages
{
    public class IndexModel : PageModel
    {
        private readonly ApplicationDbContext _context;

        public IndexModel(ApplicationDbContext context)
        {
            _context = context;
        }

        public List<Workshop> Workshops { get; set; } = new();
        public List<WorkshopCategory> Categories { get; set; } = new();

        public async Task OnGetAsync()
        {
            Categories = await _context.WorkshopCategories
                .OrderBy(c => c.DisplayOrder)
                .ThenBy(c => c.Name)
                .ToListAsync();

            Workshops = await _context.Workshops
                .Include(w => w.Category)
                .Where(w => w.IsActive)
                .OrderBy(w => w.DisplayOrder)
                .ThenBy(w => w.WorkshopDate)
                .ToListAsync();
        }
    }
}
