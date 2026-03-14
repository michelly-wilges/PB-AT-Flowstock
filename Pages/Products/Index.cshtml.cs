using FlowStock_Backend.Data;
using FlowStock_Backend.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace FlowStock_Backend.Pages.Products
{
    public class IndexModel : BasePageModel
    {
        private readonly ApplicationDbContext _context;

        public List<Product> Products { get; set; }

        public IndexModel(ApplicationDbContext context)
        {
            _context = context;
        }

        public IActionResult OnGet()
        {
            var check = CheckLogin();
            if (check != null) return check;
            Products = _context.Products.ToList();
            return Page();
        }
    }
}