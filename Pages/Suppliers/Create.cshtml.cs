using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using FlowStock_Backend.Models;
using FlowStock_Backend.Data;

namespace FlowStock_Backend.Pages.Suppliers
{
    public class CreateModel : BasePageModel
    {
        private readonly ApplicationDbContext _context;

        public CreateModel(ApplicationDbContext context)
        {
            _context = context;
        }

        [BindProperty]
        public Supplier Supplier { get; set; }

        public IActionResult OnGet()
        {
            var check = CheckLogin();
            if (check != null) return check;
            return Page();

            var role = HttpContext.Session.GetString("UserRole");
            if (role != "Administrador" && role != "Gestor")
                return RedirectToPage("/Index");
        }

        public IActionResult OnPost()
        {
            _context.Suppliers.Add(Supplier);
            _context.SaveChanges();

            return RedirectToPage("/Suppliers/Index");
        }
    }
}