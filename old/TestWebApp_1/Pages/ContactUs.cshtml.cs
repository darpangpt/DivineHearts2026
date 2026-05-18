using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using System.ComponentModel.DataAnnotations;
using TestWebApp.Data;
using TestWebApp.Models;

namespace TestWebApp.Pages
{
    public class ContactUsModel : PageModel
    {
        private readonly ApplicationDbContext _context;

        public ContactUsModel(ApplicationDbContext context)
        {
            _context = context;
        }

        [BindProperty]
        [Required(ErrorMessage = "Name is required")]
        public string Name { get; set; } = string.Empty;

        [BindProperty]
        [Required(ErrorMessage = "Email is required")]
        [EmailAddress(ErrorMessage = "Invalid email address")]
        public string Email { get; set; } = string.Empty;

        [BindProperty]
        [Phone(ErrorMessage = "Invalid phone number")]
        public string? Phone { get; set; }

        [BindProperty]
        [Required(ErrorMessage = "Please select a subject")]
        public string Subject { get; set; } = string.Empty;

        [BindProperty]
        [Required(ErrorMessage = "Message is required")]
        [MinLength(10, ErrorMessage = "Message must be at least 10 characters")]
        public string Message { get; set; } = string.Empty;

        public bool MessageSent { get; set; } = false;

        public void OnGet()
        {
            MessageSent = false;
        }

        public async Task<IActionResult> OnPostAsync()
        {
            if (!ModelState.IsValid)
            {
                return Page();
            }

            // Save to database
            var contactMessage = new ContactMessage
            {
                Name = Name,
                Email = Email,
                Phone = Phone,
                Subject = Subject,
                Message = Message,
                SubmittedDate = DateTime.Now,
                IsRead = false
            };

            _context.ContactMessages.Add(contactMessage);
            await _context.SaveChangesAsync();

            MessageSent = true;

            return Page();
        }
    }
}
