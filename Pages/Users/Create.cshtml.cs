using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using FlowStock_Backend.Data;
using FlowStock_Backend.Models;

namespace FlowStock_Backend.Pages.Users
{
    public class CreateModel : BasePageModel
    {
        private readonly ApplicationDbContext _context;
        public CreateModel(ApplicationDbContext context) => _context = context;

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
            _context.Users.Add(User);
            User.Login = User.Cpf;
            _context.SaveChanges();
            return RedirectToPage("/Users/Index");
        }
    }
}