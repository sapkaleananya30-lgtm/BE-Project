using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.AspNetCore.Http;
using System;
using System.IO;
using System.Threading.Tasks;
using be_project.Models;
using be_project.Data;

namespace be_project.Pages
{
    public class addproductsModel : PageModel
    {
        private readonly AppDbContext _context;

        public addproductsModel(AppDbContext context)
        {
            _context = context;
        }

        [BindProperty]
        public Products Product { get; set; }

        [BindProperty]
        public IFormFile Image { get; set; }

        public async Task<IActionResult> OnPostAsync()
        {
            if (Image == null || Image.Length == 0)
            {
                ModelState.AddModelError("", "Please select a valid image file.");
                return Page();
            }

            var allowedExtensions = new[] { ".jpg", ".jpeg", ".png" };
            var fileExtension = Path.GetExtension(Image.FileName).ToLower();

            if (!allowedExtensions.Contains(fileExtension))
            {
                ModelState.AddModelError("", "Only JPG, JPEG, and PNG files are allowed.");
                return Page();
            }

            var uploadsPath = Path.Combine(Directory.GetCurrentDirectory(), "wwwroot/uploads");
            if (!Directory.Exists(uploadsPath))
            {
                Directory.CreateDirectory(uploadsPath);
            }

            var fileName = Path.GetFileName(Image.FileName);
            var filePath = Path.Combine(uploadsPath, fileName);

            using (var stream = new FileStream(filePath, FileMode.Create))
            {
                await Image.CopyToAsync(stream);
            }

            Product.ImageUrl = "/uploads/" + fileName;

            _context.Products.Add(Product);
            await _context.SaveChangesAsync();

            return RedirectToPage("/Index");
        }
    }
}
