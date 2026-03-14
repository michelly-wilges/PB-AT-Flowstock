using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using FlowStock_Backend.Data;

namespace FlowStock_Backend.Pages.Users
{
    public class ToggleModel : BasePageModel
    {
        private readonly ApplicationDbContext _context;
        public ToggleModel(ApplicationDbContext context) => _context = context;

        public IActionResult OnGet(int id)
        {
            var check = CheckLogin();
            if (check != null) return check;

            if (HttpContext.Session.GetString("UserRole") != "Administrador")
                return RedirectToPage("/Index");

            var user = _context.Users.Find(id);
            if (user == null) return NotFound();

            user.Active = !user.Active;
            _context.SaveChanges();
            return RedirectToPage("/Users/Index");
        }
    }
}