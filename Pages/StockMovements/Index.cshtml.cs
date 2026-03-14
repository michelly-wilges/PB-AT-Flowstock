using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using FlowStock_Backend.Data;
using FlowStock_Backend.Models;
using Microsoft.AspNetCore.Mvc;

namespace FlowStock_Backend.Pages.StockMovements
{
    public class IndexModel : BasePageModel
    {
        private readonly ApplicationDbContext _context;
        public List<StockMovement> Movements { get; set; }
        public IndexModel(ApplicationDbContext context) => _context = context;

        public IActionResult OnGet()
        {
                var check = CheckLogin();
                if (check != null) return check;

                Movements = _context.StockMovements
                .Include(m => m.Product)
                .OrderByDescending(m => m.Date)
                .ToList();
                return Page();
        }
    }
}