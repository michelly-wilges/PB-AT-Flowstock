using FlowStock_Backend.Data;
using FlowStock_Backend.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using System.Collections.Generic;

namespace FlowStock_Backend.Pages.Lots
{
    public class CreateModel : PageModel
    {
        private readonly ApplicationDbContext _context;
        public CreateModel(ApplicationDbContext context) => _context = context;

        [BindProperty]
        public Lot Lot { get; set; }
        public List<Product> Products { get; set; }

        public void OnGet()
        {
            Products = _context.Products.ToList();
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