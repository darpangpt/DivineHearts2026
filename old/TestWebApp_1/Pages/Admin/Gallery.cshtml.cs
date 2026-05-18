using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using TestWebApp.Data;
using TestWebApp.Models;
using System.ComponentModel.DataAnnotations;

namespace TestWebApp.Pages.Admin
{
    public class GalleryModel : PageModel
    {
        private readonly ApplicationDbContext _context;
        private readonly IWebHostEnvironment _env;

        public GalleryModel(ApplicationDbContext context, IWebHostEnvironment env)
        {
            _context = context;
            _env = env;
        }

        public List<GalleryItem> Items { get; set; } = new();

        [BindProperty]
        [Required(ErrorMessage = "Title is required")]
        public string Title { get; set; } = string.Empty;

        [BindProperty]
        public string? Description { get; set; }

        [BindProperty]
        public string? Category { get; set; }

        [BindProperty]
        public IFormFile? ImageFile { get; set; }

        // For edit
        [BindProperty]
        public int EditId { get; set; }

        [BindProperty]
        public string? EditTitle { get; set; }

        [BindProperty]
        public string? EditDescription { get; set; }

        [BindProperty]
        public string? EditCategory { get; set; }

        [BindProperty]
        public IFormFile? EditImageFile { get; set; }

        public async Task OnGetAsync()
        {
            Items = await _context.GalleryItems
                .OrderByDescending(g => g.UploadedDate)
                .ToListAsync();
        }

        public async Task<IActionResult> OnPostUploadAsync()
        {
            if (string.IsNullOrWhiteSpace(Title) || ImageFile == null || ImageFile.Length == 0)
            {
                ModelState.AddModelError(string.Empty, "Title and image are required.");
                Items = await _context.GalleryItems.OrderByDescending(g => g.UploadedDate).ToListAsync();
                return Page();
            }

            var imagePath = await SaveImageAsync(ImageFile);

            _context.GalleryItems.Add(new GalleryItem
            {
                Title        = Title,
                Description  = Description,
                Category     = Category,
                ImagePath    = imagePath,
                UploadedDate = DateTime.Now
            });

            await _context.SaveChangesAsync();
            return RedirectToPage();
        }

        public async Task<IActionResult> OnPostEditAsync()
        {
            var item = await _context.GalleryItems.FindAsync(EditId);
            if (item == null) return RedirectToPage();

            item.Title       = EditTitle ?? item.Title;
            item.Description = EditDescription;
            item.Category    = EditCategory;

            if (EditImageFile != null && EditImageFile.Length > 0)
            {
                DeleteImage(item.ImagePath);
                item.ImagePath = await SaveImageAsync(EditImageFile);
            }

            await _context.SaveChangesAsync();
            return RedirectToPage();
        }

        public async Task<IActionResult> OnPostDeleteAsync(int id)
        {
            var item = await _context.GalleryItems.FindAsync(id);
            if (item != null)
            {
                DeleteImage(item.ImagePath);
                _context.GalleryItems.Remove(item);
                await _context.SaveChangesAsync();
            }

            return RedirectToPage();
        }

        private async Task<string> SaveImageAsync(IFormFile file)
        {
            var uploadsFolder = Path.Combine(_env.WebRootPath, "uploads", "gallery");
            Directory.CreateDirectory(uploadsFolder);

            var uniqueName = $"{Guid.NewGuid()}{Path.GetExtension(file.FileName)}";
            var filePath   = Path.Combine(uploadsFolder, uniqueName);

            using var stream = new FileStream(filePath, FileMode.Create);
            await file.CopyToAsync(stream);

            return $"/uploads/gallery/{uniqueName}";
        }

        private void DeleteImage(string imagePath)
        {
            if (string.IsNullOrEmpty(imagePath)) return;
            var fullPath = Path.Combine(_env.WebRootPath, imagePath.TrimStart('/'));
            if (System.IO.File.Exists(fullPath))
                System.IO.File.Delete(fullPath);
        }
    }
}
