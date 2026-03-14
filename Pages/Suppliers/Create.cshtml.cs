using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using FlowStock_Backend.Models;
using FlowStock_Backend.Data;

namespace FlowStock_Backend.Pages.Suppliers
{
    public class CreateModel : BasePageModel
    {
        private readonly ApplicationDbContext _context;
        private readonly AuditService _audit;

        public CreateModel(ApplicationDbContext context, AuditService audit)
        {
            _context = context;
            _audit = audit;
        }

        [BindProperty]
        public Supplier Supplier { get; set; }

        public IActionResult OnGet()
        {
            var check = CheckLogin();
            if (check != null) return check;

            var role = HttpContext.Session.GetString("UserRole");
            if (role != "Administrador" && role != "Gestor")
                return RedirectToPage("/Index");

            return Page();
        }

        public IActionResult OnPost()
        {
            _context.Suppliers.Add(Supplier);
            _context.SaveChanges();

            _audit.Log("Create", "Supplier",
                HttpContext.Session.GetString("UserName"),
                $"Supplier: {Supplier.Name}");

            return RedirectToPage("/Suppliers/Index");
        }
    }
}