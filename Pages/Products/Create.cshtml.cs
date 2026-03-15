using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using FlowStock_Backend.Models;
using FlowStock_Backend.Data;

namespace FlowStock_Backend.Pages.Products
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
        public Product Product { get; set; }
        public List<Supplier> Suppliers { get; set; }
        public string? ErrorMessage { get; set; }

        public IActionResult OnGet()
        {
            var check = CheckLogin();
            if (check != null) return check;

            Suppliers = _context.Suppliers.ToList();
            return Page();
        }

        public IActionResult OnPost()
        {
            try
            {
                Product.Barcode = Product.Barcode ?? "";
                Product.Description = Product.Description ?? "";
                _context.Products.Add(Product);
                _context.SaveChanges();

                _audit.Log("Create", "Product",
                    HttpContext.Session.GetString("UserName"),
                    $"Product: {Product.Name}");

                return RedirectToPage("/Products/Index");
            }
            catch (Exception ex)
            {
                ErrorMessage = "Error saving product: " + ex.Message;
                Suppliers = _context.Suppliers.ToList();
                return Page();
            }
        }
    }
}