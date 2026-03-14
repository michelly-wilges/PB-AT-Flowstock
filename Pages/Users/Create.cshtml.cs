using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using FlowStock_Backend.Data;
using FlowStock_Backend.Models;

namespace FlowStock_Backend.Pages.Users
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
        public User User { get; set; }
        public List<AccessProfile> Profiles { get; set; }
        public string? ErrorMessage { get; set; }

        public IActionResult OnGet()
        {
            var check = CheckLogin();
            if (check != null) return check;

            if (HttpContext.Session.GetString("UserRole") != "Administrador")
                return RedirectToPage("/Index");

            Profiles = _context.AccessProfiles.ToList();
            return Page();
        }

        public IActionResult OnPost()
        {
            if (_context.Users.Any(u => u.Cpf == User.Cpf))
            {
                ErrorMessage = "CPF already registered.";
                Profiles = _context.AccessProfiles.ToList();
                return Page();
            }

            User.Active = true;
            User.Login = User.Cpf;
            _context.Users.Add(User);
            _context.SaveChanges();

            _audit.Log("Create", "User",
                HttpContext.Session.GetString("UserName"),
                $"User: {User.Name}");

            return RedirectToPage("/Users/Index");
        }
    }
}