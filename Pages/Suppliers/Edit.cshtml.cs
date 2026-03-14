using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using FlowStock_Backend.Data;
using FlowStock_Backend.Models;

namespace FlowStock_Backend.Pages.Suppliers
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
        public Supplier Supplier { get; set; }

        public IActionResult OnGet(int id)
        {
            var check = CheckLogin();
            if (check != null) return check;

            var role = HttpContext.Session.GetString("UserRole");
            if (role != "Administrador" && role != "Gestor")
                return RedirectToPage("/Index");

            Supplier = _context.Suppliers.Find(id);
            if (Supplier == null) return NotFound();
            return Page();
        }

        public IActionResult OnPost()
        {
            _context.Suppliers.Update(Supplier);
            _context.SaveChanges();

            _audit.Log("Edit", "Supplier",
                HttpContext.Session.GetString("UserName"),
                $"Supplier: {Supplier.Name}");

            return RedirectToPage("/Suppliers/Index");
        }
    }
}