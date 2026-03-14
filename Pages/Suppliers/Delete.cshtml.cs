using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using FlowStock_Backend.Data;

namespace FlowStock_Backend.Pages.Suppliers
{
    public class DeleteModel : PageModel
    {
        private readonly ApplicationDbContext _context;
        public DeleteModel(ApplicationDbContext context) => _context = context;

        public IActionResult OnGet(int id)
        {
            var supplier = _context.Suppliers.Find(id);
            if (supplier == null) return NotFound();
            _context.Suppliers.Remove(supplier);
            _context.SaveChanges();
            return RedirectToPage("/Suppliers/Index");
        }
    }
}