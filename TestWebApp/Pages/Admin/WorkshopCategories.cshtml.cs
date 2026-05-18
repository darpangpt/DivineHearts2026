using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using TestWebApp.Data;
using TestWebApp.Models;
using System.ComponentModel.DataAnnotations;

namespace TestWebApp.Pages.Admin
{
    public class WorkshopCategoriesModel : PageModel
    {
        private readonly ApplicationDbContext _context;

        public WorkshopCategoriesModel(ApplicationDbContext context)
        {
            _context = context;
        }

        public List<WorkshopCategory> Categories { get; set; } = new();

        [BindProperty]
        [Required(ErrorMessage = "Name is required")]
        public string NewName { get; set; } = string.Empty;

        [BindProperty]
        public string? NewDescription { get; set; }

        [BindProperty]
        public int NewDisplayOrder { get; set; } = 0;

        [BindProperty]
        public int EditId { get; set; }

        [BindProperty]
        public string? EditName { get; set; }

        [BindProperty]
        public string? EditDescription { get; set; }

        [BindProperty]
        public int EditDisplayOrder { get; set; }

        public async Task OnGetAsync()
        {
            Categories = await _context.WorkshopCategories
                .OrderBy(c => c.DisplayOrder)
                .ThenBy(c => c.Name)
                .Include(c => c.Workshops)
                .ToListAsync();
        }

        public async Task<IActionResult> OnPostAddAsync()
        {
            if (string.IsNullOrWhiteSpace(NewName))
            {
                ModelState.AddModelError(string.Empty, "Category name is required.");
                Categories = await LoadAsync();
                return Page();
            }

            _context.WorkshopCategories.Add(new WorkshopCategory
            {
                Name         = NewName.Trim(),
                Description  = NewDescription,
                DisplayOrder = NewDisplayOrder
            });

            await _context.SaveChangesAsync();
            return RedirectToPage();
        }

        public async Task<IActionResult> OnPostEditAsync()
        {
            var cat = await _context.WorkshopCategories.FindAsync(EditId);
            if (cat == null) return RedirectToPage();

            cat.Name         = EditName?.Trim() ?? cat.Name;
            cat.Description  = EditDescription;
            cat.DisplayOrder = EditDisplayOrder;

            await _context.SaveChangesAsync();
            return RedirectToPage();
        }

        public async Task<IActionResult> OnPostDeleteAsync(int id)
        {
            var cat = await _context.WorkshopCategories.FindAsync(id);
            if (cat != null)
            {
                // Unlink workshops rather than cascade-deleting them
                var workshops = await _context.Workshops.Where(w => w.CategoryId == id).ToListAsync();
                foreach (var w in workshops) w.CategoryId = null;

                _context.WorkshopCategories.Remove(cat);
                await _context.SaveChangesAsync();
            }
            return RedirectToPage();
        }

        private Task<List<WorkshopCategory>> LoadAsync() =>
            _context.WorkshopCategories
                .OrderBy(c => c.DisplayOrder)
                .ThenBy(c => c.Name)
                .Include(c => c.Workshops)
                .ToListAsync();
    }
}
