using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using TestWebApp.Data;
using TestWebApp.Models;

namespace TestWebApp.Pages.Admin
{
    public class ContactMessagesModel : PageModel
    {
        private readonly ApplicationDbContext _context;

        public ContactMessagesModel(ApplicationDbContext context)
        {
            _context = context;
        }

        public List<ContactMessage> ContactMessages { get; set; } = new();

        public async Task OnGetAsync()
        {
            ContactMessages = await _context.ContactMessages
                .OrderByDescending(m => m.SubmittedDate)
                .ToListAsync();
        }

        public async Task<IActionResult> OnPostMarkAsReadAsync(int id)
        {
            var message = await _context.ContactMessages.FindAsync(id);
            if (message != null)
            {
                message.IsRead = true;
                await _context.SaveChangesAsync();
            }

            return RedirectToPage();
        }

        public async Task<IActionResult> OnPostDeleteAsync(int id)
        {
            var message = await _context.ContactMessages.FindAsync(id);
            if (message != null)
            {
                _context.ContactMessages.Remove(message);
                await _context.SaveChangesAsync();
            }

            return RedirectToPage();
        }
    }
}
