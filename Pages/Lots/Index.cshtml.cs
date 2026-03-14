using FlowStock_Backend.Data;
using FlowStock_Backend.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using System.Collections.Generic;

namespace FlowStock_Backend.Pages.Lots
{
    public class IndexModel : BasePageModel
    {
        private readonly ApplicationDbContext _context;
        public List<Lot> Lots { get; set; }
        public IndexModel(ApplicationDbContext context) => _context = context;

        public IActionResult OnGet()
        {
                var check = CheckLogin();
                if (check != null) return check;

                Lots = _context.Lots.Include(l => l.Product).ToList();
                return Page();
        }
    }
}