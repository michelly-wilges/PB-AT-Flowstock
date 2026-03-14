using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using FlowStock_Backend.Data;
using FlowStock_Backend.Models;

namespace FlowStock_Backend.Pages.Users
{
    public class EditModel : BasePageModel
    {
        private readonly ApplicationDbContext _context;
        public EditModel(ApplicationDbContext context) => _context = context;

        [BindProperty]
        public User User { get; set; }
        public List<AccessProfile> Profiles { get; set; }

        public IActionResult OnGet(int id)
        {
            var check = CheckLogin();
            if (check != null) return check;

            if (HttpContext.Session.GetString("UserRole") != "Administrador")
                return RedirectToPage("/Index");

            User = _context.Users.Find(id);
            if (User == null) return NotFound();
            Profiles = _context.AccessProfiles.ToList();
            return Page();
        }

        public IActionResult OnPost()
        {
            _context.Users.Update(User);
            _context.SaveChanges();
            return RedirectToPage("/Users/Index");
        }
    }
}