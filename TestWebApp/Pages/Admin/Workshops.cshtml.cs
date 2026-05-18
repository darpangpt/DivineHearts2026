using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using TestWebApp.Data;
using TestWebApp.Models;
using System.ComponentModel.DataAnnotations;

namespace TestWebApp.Pages.Admin
{
    public class WorkshopsModel : PageModel
    {
        private readonly ApplicationDbContext _context;
        private readonly IWebHostEnvironment _env;

        public WorkshopsModel(ApplicationDbContext context, IWebHostEnvironment env)
        {
            _context = context;
            _env = env;
        }

        public List<Workshop> Items { get; set; } = new();
        public List<SelectListItem> CategoryOptions { get; set; } = new();

        // --- Add form ---
        [BindProperty]
        [Required(ErrorMessage = "Title is required")]
        public string NewTitle { get; set; } = string.Empty;

        [BindProperty]
        public int? NewCategoryId { get; set; }

        [BindProperty]
        public string? NewDescription { get; set; }

        [BindProperty]
        public DateTime NewWorkshopDate { get; set; } = DateTime.Today;

        [BindProperty]
        public string? NewDuration { get; set; }

        [BindProperty]
        public string? NewFormat { get; set; }

        [BindProperty]
        public IFormFile? NewImageFile { get; set; }

        [BindProperty]
        public bool NewIsActive { get; set; } = true;

        [BindProperty]
        public int NewDisplayOrder { get; set; } = 0;

        // --- Edit form ---
        [BindProperty]
        public int EditId { get; set; }

        [BindProperty]
        public string? EditTitle { get; set; }

        [BindProperty]
        public int? EditCategoryId { get; set; }

        [BindProperty]
        public string? EditDescription { get; set; }

        [BindProperty]
        public DateTime EditWorkshopDate { get; set; }

        [BindProperty]
        public string? EditDuration { get; set; }

        [BindProperty]
        public string? EditFormat { get; set; }

        [BindProperty]
        public IFormFile? EditImageFile { get; set; }

        [BindProperty]
        public bool EditIsActive { get; set; }

        [BindProperty]
        public int EditDisplayOrder { get; set; }

        public async Task OnGetAsync()
        {
            Items = await _context.Workshops
                .Include(w => w.Category)
                .OrderBy(w => w.DisplayOrder)
                .ThenByDescending(w => w.WorkshopDate)
                .ToListAsync();
            CategoryOptions = await BuildCategoryOptionsAsync();
        }

        public async Task<IActionResult> OnPostAddAsync()
        {
            if (string.IsNullOrWhiteSpace(NewTitle))
            {
                ModelState.AddModelError(string.Empty, "Title is required.");
                Items = await LoadItemsAsync();
                CategoryOptions = await BuildCategoryOptionsAsync();
                return Page();
            }

            string? imagePath = null;
            if (NewImageFile != null && NewImageFile.Length > 0)
                imagePath = await SaveImageAsync(NewImageFile);

            _context.Workshops.Add(new Workshop
            {
                Title        = NewTitle,
                CategoryId   = NewCategoryId,
                Description  = NewDescription,
                WorkshopDate = NewWorkshopDate,
                Duration     = NewDuration,
                Format       = NewFormat,
                ImagePath    = imagePath,
                IsActive     = NewIsActive,
                DisplayOrder = NewDisplayOrder
            });

            await _context.SaveChangesAsync();
            return RedirectToPage();
        }

        public async Task<IActionResult> OnPostEditAsync()
        {
            var item = await _context.Workshops.FindAsync(EditId);
            if (item == null) return RedirectToPage();

            item.Title        = EditTitle ?? item.Title;
            item.CategoryId   = EditCategoryId;
            item.Description  = EditDescription;
            item.WorkshopDate = EditWorkshopDate;
            item.Duration     = EditDuration;
            item.Format       = EditFormat;
            item.IsActive     = EditIsActive;
            item.DisplayOrder = EditDisplayOrder;

            if (EditImageFile != null && EditImageFile.Length > 0)
                item.ImagePath = await SaveImageAsync(EditImageFile);

            await _context.SaveChangesAsync();
            return RedirectToPage();
        }

        public async Task<IActionResult> OnPostDeleteAsync(int id)
        {
            var item = await _context.Workshops.FindAsync(id);
            if (item != null)
            {
                if (!string.IsNullOrEmpty(item.ImagePath))
                {
                    var physical = Path.Combine(_env.WebRootPath, item.ImagePath.TrimStart('/'));
                    if (System.IO.File.Exists(physical))
                        System.IO.File.Delete(physical);
                }
                _context.Workshops.Remove(item);
                await _context.SaveChangesAsync();
            }
            return RedirectToPage();
        }

        private async Task<List<Workshop>> LoadItemsAsync() =>
            await _context.Workshops
                .Include(w => w.Category)
                .OrderBy(w => w.DisplayOrder)
                .ThenByDescending(w => w.WorkshopDate)
                .ToListAsync();

        private async Task<List<SelectListItem>> BuildCategoryOptionsAsync()
        {
            var cats = await _context.WorkshopCategories
                .OrderBy(c => c.DisplayOrder).ThenBy(c => c.Name)
                .ToListAsync();
            var list = cats.Select(c => new SelectListItem(c.Name, c.Id.ToString())).ToList();
            list.Insert(0, new SelectListItem("-- No Category --", ""));
            return list;
        }

        private async Task<string> SaveImageAsync(IFormFile file)
        {
            var uploads = Path.Combine(_env.WebRootPath, "images", "workshops");
            Directory.CreateDirectory(uploads);
            var fileName = $"{Guid.NewGuid()}{Path.GetExtension(file.FileName)}";
            var filePath = Path.Combine(uploads, fileName);
            using var stream = new FileStream(filePath, FileMode.Create);
            await file.CopyToAsync(stream);
            return $"/images/workshops/{fileName}";
        }
    }
}
