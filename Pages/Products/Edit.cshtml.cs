using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using FlowStock_Backend.Data;
using FlowStock_Backend.Models;

namespace FlowStock_Backend.Pages.Products
{
    public class EditModel : BasePageModel
    {
        private readonly ApplicationDbContext _context;
        private readonly AuditService _audit;

        public EditModel(ApplicationDbContext context, AuditService audit)
        {
            _context = context;
            _audit = audit;
        }

        [BindProperty]
        public Product Product { get; set; }
        public List<Supplier> Suppliers { get; set; }

        public IActionResult OnGet(int id)
        {
            var check = CheckLogin();
            if (check != null) return check;

            Product = _context.Products.Find(id);
            if (Product == null) return NotFound();
            Suppliers = _context.Suppliers.ToList();
            return Page();
        }

        public IActionResult OnPost()
        {
            _context.Products.Update(Product);
            _context.SaveChanges();

            _audit.Log("Edit", "Product",
                HttpContext.Session.GetString("UserName"),
                $"Product: {Product.Name}");

            return RedirectToPage("/Products/Index");
        }
    }
}