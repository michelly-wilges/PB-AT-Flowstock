using FlowStock_Backend.Data;
using FlowStock_Backend.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using System.Collections.Generic;

namespace FlowStock_Backend.Pages.Lots
{
    public class CreateModel : BasePageModel
    {
        private readonly ApplicationDbContext _context;
        public CreateModel(ApplicationDbContext context) => _context = context;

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

            return RedirectToPage("/Lots/Index");
        }
    }
}