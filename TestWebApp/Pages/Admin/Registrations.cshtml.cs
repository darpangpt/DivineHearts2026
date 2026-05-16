using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using System.Text;
using TestWebApp.Data;
using TestWebApp.Models;

namespace TestWebApp.Pages.Admin
{
    public class RegistrationsModel : PageModel
    {
        private readonly ApplicationDbContext _context;

        public RegistrationsModel(ApplicationDbContext context)
        {
            _context = context;
        }

        public List<Registration> Registrations { get; set; } = new();

        public async Task OnGetAsync()
        {
            Registrations = await _context.Registrations
                .OrderByDescending(r => r.RegistrationDate)
                .ToListAsync();
        }

        public async Task<IActionResult> OnPostDeleteAsync(int id)
        {
            var registration = await _context.Registrations.FindAsync(id);
            if (registration != null)
            {
                _context.Registrations.Remove(registration);
                await _context.SaveChangesAsync();
            }

            return RedirectToPage();
        }

        public async Task<IActionResult> OnPostExportCsvAsync()
        {
            var registrations = await _context.Registrations
                .OrderByDescending(r => r.RegistrationDate)
                .ToListAsync();

            var csv = new StringBuilder();

            // Header row
            csv.AppendLine("ID,Full Name,Email,Phone Number,Gender,Age,Category,Location,Country,Referred By,Registration Date,Comments");

            // Data rows
            foreach (var r in registrations)
            {
                csv.AppendLine(string.Join(",",
                    r.Id,
                    $"\"{r.FullName.Replace("\"", "\"\"")}\"",
                    $"\"{r.Email}\"",
                    $"\"{r.PhoneNumber}\"",
                    $"\"{r.Gender}\"",
                    $"\"{r.Age}\"",
                    $"\"{r.SelectedCourse.Replace("\"", "\"\"")}\"",
                    $"\"{r.Location}\"",
                    $"\"{r.Country}\"",
                    $"\"{(r.ReferrerNameAndLocation ?? string.Empty).Replace("\"", "\"\"")}\"",
                    $"\"{r.RegistrationDate:yyyy-MM-dd HH:mm}\"",
                    $"\"{(r.Comments ?? string.Empty).Replace("\"", "\"\"")}\""));
            }

            var fileName = $"DivineHearts_Registrations_{DateTime.Now:yyyyMMdd_HHmm}.csv";
            var bytes    = Encoding.UTF8.GetPreamble().Concat(Encoding.UTF8.GetBytes(csv.ToString())).ToArray();

            return File(bytes, "text/csv", fileName);
        }
    }
}
