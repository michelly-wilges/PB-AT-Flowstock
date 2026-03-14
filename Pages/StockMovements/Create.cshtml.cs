using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using FlowStock_Backend.Data;
using FlowStock_Backend.Models;

namespace FlowStock_Backend.Pages.StockMovements
{
    public class CreateModel : BasePageModel
    {
        private readonly ApplicationDbContext _context;
        public CreateModel(ApplicationDbContext context) => _context = context;

        [BindProperty]
        public StockMovement StockMovement { get; set; }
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
            var product = _context.Products.Find(StockMovement.ProductId);
            if (product != null)
            {
                if (StockMovement.Type == "IN")
                {
                    product.Quantity += StockMovement.Quantity;
                }
                else if (StockMovement.Type == "OUT")
                {
                    product.Quantity -= StockMovement.Quantity;
                }
                else if (StockMovement.Type == "LOSS")
                {
                    product.Quantity -= StockMovement.Quantity;
                    StockMovement.Reason = string.IsNullOrEmpty(StockMovement.Reason)
                        ? "Loss by expiration"
                        : StockMovement.Reason;
                }
            }

            StockMovement.Date = DateTime.Now;
            _context.StockMovements.Add(StockMovement);
            _context.SaveChanges();
            return RedirectToPage("/StockMovements/Index");
        }
    }
}