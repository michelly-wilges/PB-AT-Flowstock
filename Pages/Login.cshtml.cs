using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using FlowStock_Backend.Data;

namespace FlowStock_Backend.Pages
{
    public class LoginModel : PageModel
    {
        private readonly ApplicationDbContext _context;
        public LoginModel(ApplicationDbContext context) => _context = context;

        [BindProperty]
        public string Cpf { get; set; }

        [BindProperty]
        public string Password { get; set; }

        public string? ErrorMessage { get; set; }

        public void OnGet() { }

        public async Task<IActionResult> OnPostAsync()
        {
            var user = await _context.Users
                .Include(u => u.AccessProfile)
                .FirstOrDefaultAsync(u => u.Cpf == Cpf && u.Password == Password && u.Active);

            if (user == null)
            {
                ErrorMessage = "Invalid CPF or password.";
                return Page();
            }

            HttpContext.Session.SetString("UserName", user.Name);
            HttpContext.Session.SetString("UserRole", user.AccessProfile.ProfileName);
            HttpContext.Session.SetString("UserCpf", user.Cpf);

            return RedirectToPage("/Index");
        }
    }
}