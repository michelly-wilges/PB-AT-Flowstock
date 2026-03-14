using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using FlowStock_Backend.Data;

namespace FlowStock_Backend.Pages.Products
{
    public class DeleteModel : BasePageModel
    {
        private readonly ApplicationDbContext _context;
        private readonly AuditService _audit;

        public DeleteModel(ApplicationDbContext context, AuditService audit)
        {
            _context = context;
            _audit = audit;
        }

        public IActionResult OnGet(int id)
        {
            var check = CheckLogin();
            if (check != null) return check;

            var product = _context.Products.Find(id);
            if (product == null) return NotFound();

            _context.Products.Remove(product);
            _context.SaveChanges();

            _audit.Log("Delete", "Product",
                HttpContext.Session.GetString("UserName"),
                $"Product: {product.Name}");

            return RedirectToPage("/Products/Index");
        }
    }
}