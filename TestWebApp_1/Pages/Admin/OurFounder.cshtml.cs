using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using TestWebApp.Data;
using TestWebApp.Models;

namespace TestWebApp.Pages.Admin
{
    public class OurFounderModel : PageModel
    {
        private readonly ApplicationDbContext _context;
        private readonly IWebHostEnvironment _env;

        public OurFounderModel(ApplicationDbContext context, IWebHostEnvironment env)
        {
            _context = context;
            _env = env;
        }

        [BindProperty]
        public FounderProfile Profile { get; set; } = new();

        [BindProperty]
        public IFormFile? PhotoFile { get; set; }

        public async Task OnGetAsync()
        {
            Profile = await _context.FounderProfiles.FirstOrDefaultAsync() ?? new FounderProfile();
        }

        public async Task<IActionResult> OnPostAsync()
        {
            // Remove PhotoPath from validation since it's managed separately
            ModelState.Remove("Profile.PhotoPath");

            if (!ModelState.IsValid)
                return Page();

            var existing = await _context.FounderProfiles.FirstOrDefaultAsync();

            if (PhotoFile != null && PhotoFile.Length > 0)
            {
                if (existing != null && !string.IsNullOrEmpty(existing.PhotoPath))
                    DeleteFile(existing.PhotoPath);

                Profile.PhotoPath = await SavePhotoAsync(PhotoFile);
            }
            else if (existing != null)
            {
                Profile.PhotoPath = existing.PhotoPath;
            }

            if (existing == null)
            {
                _context.FounderProfiles.Add(Profile);
            }
            else
            {
                Profile.Id = existing.Id;
                _context.Entry(existing).CurrentValues.SetValues(Profile);
            }

            await _context.SaveChangesAsync();
            TempData["Success"] = "Founder profile updated successfully.";
            return RedirectToPage();
        }

        private async Task<string> SavePhotoAsync(IFormFile file)
        {
            var folder = Path.Combine(_env.WebRootPath, "uploads", "founder");
            Directory.CreateDirectory(folder);
            var fileName = $"{Guid.NewGuid()}{Path.GetExtension(file.FileName)}";
            var path     = Path.Combine(folder, fileName);
            using var stream = new FileStream(path, FileMode.Create);
            await file.CopyToAsync(stream);
            return $"/uploads/founder/{fileName}";
        }

        private void DeleteFile(string filePath)
        {
            var full = Path.Combine(_env.WebRootPath, filePath.TrimStart('/'));
            if (System.IO.File.Exists(full))
                System.IO.File.Delete(full);
        }
    }
}
