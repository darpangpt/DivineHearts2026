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

        public async Task OnGetAsync()
        {
            Workshops = await _context.Workshops
                .Where(w => w.IsActive)
                .OrderBy(w => w.DisplayOrder)
                .ThenBy(w => w.WorkshopDate)
                .ToListAsync();
        }
    }
}
