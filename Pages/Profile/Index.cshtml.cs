using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using FlowStock_Backend.Data;
using FlowStock_Backend.Models;

namespace FlowStock_Backend.Pages.Profile
{
    public class ProfileModel : BasePageModel
    {
        private readonly ApplicationDbContext _context;
        private readonly AuditService _audit;

        public ProfileModel(ApplicationDbContext context, AuditService audit)
        {
            _context = context;
            _audit = audit;
        }

        public User CurrentUser { get; set; }

        [BindProperty]
        public string Email { get; set; }

        [BindProperty]
        public string CurrentPassword { get; set; }

        [BindProperty]
        public string? NewPassword { get; set; }

        [BindProperty]
        public string? ConfirmPassword { get; set; }

        public string? SuccessMessage { get; set; }
        public string? ErrorMessage { get; set; }

        public IActionResult OnGet()
        {
            var check = CheckLogin();
            if (check != null) return check;

            var cpf = HttpContext.Session.GetString("UserCpf");
            CurrentUser = _context.Users
                .Include(u => u.AccessProfile)
                .FirstOrDefault(u => u.Cpf == cpf);

            if (CurrentUser == null) return RedirectToPage("/Login");

            Email = CurrentUser.Email;
            return Page();
        }

        public IActionResult OnPost()
        {
            var check = CheckLogin();
            if (check != null) return check;

            var cpf = HttpContext.Session.GetString("UserCpf");
            var user = _context.Users
                .Include(u => u.AccessProfile)
                .FirstOrDefault(u => u.Cpf == cpf);

            if (user == null) return RedirectToPage("/Login");

            CurrentUser = user;

            if (user.Password != CurrentPassword)
            {
                ErrorMessage = "Current password is incorrect.";
                return Page();
            }

            if (!string.IsNullOrEmpty(NewPassword))
            {
                if (NewPassword != ConfirmPassword)
                {
                    ErrorMessage = "New passwords do not match.";
                    return Page();
                }
                user.Password = NewPassword;
            }

            user.Email = Email;
            _context.Users.Update(user);
            _context.SaveChanges();

            _audit.Log("Edit", "Profile",
                HttpContext.Session.GetString("UserName"),
                $"User: {user.Name} updated profile");

            SuccessMessage = "Profile updated successfully!";
            return Page();
        }
    }
}