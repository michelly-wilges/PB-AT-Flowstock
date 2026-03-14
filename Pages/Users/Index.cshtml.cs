using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using FlowStock_Backend.Data;
using FlowStock_Backend.Models;

namespace FlowStock_Backend.Pages.Users
{
    public class IndexModel : BasePageModel
    {
        private readonly ApplicationDbContext _context;
        public List<User> Users { get; set; }
        public IndexModel(ApplicationDbContext context) => _context = context;

        public IActionResult OnGet()
        {
            var check = CheckLogin();
            if (check != null) return check;

            if (HttpContext.Session.GetString("UserRole") != "Administrador")
                return RedirectToPage("/Index");

            Users = _context.Users
                .Include(u => u.AccessProfile)
                .ToList();
            return Page();
        }
    }
}