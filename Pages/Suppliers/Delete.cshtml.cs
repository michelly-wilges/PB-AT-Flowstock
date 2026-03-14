using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using FlowStock_Backend.Data;

namespace FlowStock_Backend.Pages.Suppliers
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

            var role = HttpContext.Session.GetString("UserRole");
            if (role != "Administrador" && role != "Gestor")
                return RedirectToPage("/Index");

            var supplier = _context.Suppliers.Find(id);
            if (supplier == null) return NotFound();

            _context.Suppliers.Remove(supplier);
            _context.SaveChanges();

            _audit.Log("Delete", "Supplier",
                HttpContext.Session.GetString("UserName"),
                $"Supplier: {supplier.Name}");

            return RedirectToPage("/Suppliers/Index");
        }
    }
}