using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using FlowStock_Backend.Data;
using FlowStock_Backend.Models;

namespace FlowStock_Backend.Pages.Products
{
    public class EditModel : PageModel
    {
        private readonly ApplicationDbContext _context;

        public EditModel(ApplicationDbContext context) => _context = context;

        [BindProperty]
        public Product Product { get; set; }

        public IActionResult OnGet(int id)
        {
            Product = _context.Products.Find(id);
            if (Product == null) return NotFound();
            return Page();
        }

        public IActionResult OnPost()
        {
            _context.Products.Update(Product);
            _context.SaveChanges();
            return RedirectToPage("/Products/Index");
        }
    }
}