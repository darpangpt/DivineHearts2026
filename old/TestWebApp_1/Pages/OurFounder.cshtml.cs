using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using TestWebApp.Data;
using TestWebApp.Models;

namespace TestWebApp.Pages
{
    public class OurFounderModel : PageModel
    {
        private readonly ApplicationDbContext _context;

        public OurFounderModel(ApplicationDbContext context)
        {
            _context = context;
        }

        public FounderProfile Profile { get; set; } = new();

        public async Task OnGetAsync()
        {
            Profile = await _context.FounderProfiles.FirstOrDefaultAsync() ?? new FounderProfile();
        }
    }
}
