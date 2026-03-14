using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using FlowStock_Backend.Data;
using FlowStock_Backend.Models;

namespace FlowStock_Backend.Pages.AuditLogs
{
    public class IndexModel : BasePageModel
    {
        private readonly ApplicationDbContext _context;
        public List<AuditLog> Logs { get; set; }
        public IndexModel(ApplicationDbContext context) => _context = context;

        public IActionResult OnGet()
        {
            var check = CheckLogin();
            if (check != null) return check;

            if (HttpContext.Session.GetString("UserRole") != "Administrador")
                return RedirectToPage("/Index");

            Logs = _context.AuditLogs
                .OrderByDescending(l => l.Date)
                .ToList();
            return Page();
        }
    }
}