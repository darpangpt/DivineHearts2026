using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using TestWebApp.Data;
using TestWebApp.Models;

namespace TestWebApp.Pages.Admin
{
    public class IndexModel : PageModel
    {
        private readonly ApplicationDbContext _context;

        public IndexModel(ApplicationDbContext context)
        {
            _context = context;
        }

        public int TotalRegistrations { get; set; }
        public int TotalContactMessages { get; set; }
        public int UnreadMessages { get; set; }
        public List<Registration> RecentRegistrations { get; set; } = new();
        public List<ContactMessage> RecentContactMessages { get; set; } = new();

        public async Task OnGetAsync()
        {
            TotalRegistrations = await _context.Registrations.CountAsync();
            TotalContactMessages = await _context.ContactMessages.CountAsync();
            UnreadMessages = await _context.ContactMessages.CountAsync(m => !m.IsRead);

            RecentRegistrations = await _context.Registrations
                .OrderByDescending(r => r.RegistrationDate)
                .Take(5)
                .ToListAsync();

            RecentContactMessages = await _context.ContactMessages
                .OrderByDescending(m => m.SubmittedDate)
                .Take(5)
                .ToListAsync();
        }
    }
}
