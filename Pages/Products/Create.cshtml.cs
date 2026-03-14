using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using FlowStock_Backend.Models;
using FlowStock_Backend.Data;

namespace FlowStock_Backend.Pages.Products
{
    public class CreateModel : PageModel
    {
        private readonly ApplicationDbContext _context;

        public CreateModel(ApplicationDbContext context)
        {
            _context = context;
        }

        [BindProperty]
        public Product Product { get; set; }

        public string ErrorMessage { get; set; }

        public void OnGet()
        {
        }

        public IActionResult OnPost()
        {
            if (!ModelState.IsValid)
            {
                ErrorMessage = "Please fill in all required fields.";
                return Page();
            }

            try
            {
                Product.Barcode = Product.Barcode ?? "";
                Product.Description = Product.Description ?? "";
                _context.Products.Add(Product);
                _context.SaveChanges();
                return RedirectToPage("/Products/Index");
            }
            catch (Exception ex)
            {
                ErrorMessage = "Error saving product: " + ex.Message;
                return Page();
            }
        }
    }
}