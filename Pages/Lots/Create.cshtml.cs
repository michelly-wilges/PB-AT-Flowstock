using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using FlowStock_Backend.Data;
using FlowStock_Backend.Models;

namespace FlowStock_Backend.Pages.Lots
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
        public Lot Lot { get; set; }
        public List<Product> Products { get; set; }

        public IActionResult OnGet()
        {
            var check = CheckLogin();
            if (check != null) return check;

            Products = _context.Products.ToList();
            return Page();
        }

        public IActionResult OnPost()
        {
            if (Lot.ExpirationDate.HasValue)
                Lot.ExpirationDate = Lot.ExpirationDate.Value.ToUniversalTime();

            _context.Lots.Add(Lot);
            _context.SaveChanges();

            _audit.Log("Create", "Lot",
                HttpContext.Session.GetString("UserName"),
                $"Lot: {Lot.Number} | Product ID: {Lot.ProductId}");

            return RedirectToPage("/Lots/Index");
        }
    }
}