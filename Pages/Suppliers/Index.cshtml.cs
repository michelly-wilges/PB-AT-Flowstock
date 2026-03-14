using FlowStock_Backend.Data;
using FlowStock_Backend.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace FlowStock_Backend.Pages.Suppliers
{
    public class IndexModel : BasePageModel
    {
        private readonly ApplicationDbContext _context;

        public List<Supplier> Suppliers { get; set; }

        public IndexModel(ApplicationDbContext context)
        {
            _context = context;
        }

        public IActionResult OnGet()
        {
            var check = CheckLogin();
            if (check != null) return check;

            var role = HttpContext.Session.GetString("UserRole");
            if (role != "Administrador" && role != "Gestor")
                return RedirectToPage("/Index");

            Suppliers = _context.Suppliers.ToList();
            return Page();
        }
    }
}