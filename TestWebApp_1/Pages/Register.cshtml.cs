using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using System.ComponentModel.DataAnnotations;
using TestWebApp.Data;
using TestWebApp.Models;

namespace TestWebApp.Pages
{
    public class RegisterModel : PageModel
    {
        private readonly ApplicationDbContext _context;

        public RegisterModel(ApplicationDbContext context)
        {
            _context = context;
        }

        [BindProperty]
        [Required(ErrorMessage = "Full name is required")]
        public string FullName { get; set; } = string.Empty;

        [BindProperty]
        [EmailAddress(ErrorMessage = "Invalid email address")]
        public string? Email { get; set; }

        [BindProperty]
        [Required(ErrorMessage = "Phone number is required")]
        [Phone(ErrorMessage = "Invalid phone number")]
        public string PhoneNumber { get; set; } = string.Empty;

        [BindProperty]
        [Required(ErrorMessage = "Please select a course")]
        public string SelectedCourse { get; set; } = string.Empty;

        [BindProperty]
        public string? ExperienceLevel { get; set; }

        [BindProperty]
        public string? Comments { get; set; }

        [BindProperty]
        [Range(1, 100, ErrorMessage = "Age must be between 1 and 100")]
        public int? Age { get; set; }

        [BindProperty]
        public string? Location { get; set; }

        [BindProperty]
        [Required(ErrorMessage = "Please select your gender")]
        public string Gender { get; set; } = string.Empty;

        [BindProperty]
        public string? ReferrerNameAndLocation { get; set; }

        [BindProperty]
        public string? Country { get; set; }

        public bool IsRegistered { get; set; } = false;

        public void OnGet()
        {
            IsRegistered = false;
        }

        public async Task<IActionResult> OnPostAsync()
        {
            if (!ModelState.IsValid)
            {
                return Page();
            }

            var registration = new Registration
            {
                FullName                = FullName,
                Email                   = string.IsNullOrWhiteSpace(Email) ? null : Email,
                PhoneNumber             = PhoneNumber,
                SelectedCourse          = SelectedCourse,
                ExperienceLevel         = ExperienceLevel ?? string.Empty,
                Comments                = Comments,
                Age                     = Age,
                Location                = Location,
                Gender                  = Gender,
                ReferrerNameAndLocation = ReferrerNameAndLocation,
                Country                 = Country,
                RegistrationDate        = DateTime.Now
            };

            _context.Registrations.Add(registration);
            await _context.SaveChangesAsync();

            IsRegistered = true;

            return Page();
        }
    }
}
