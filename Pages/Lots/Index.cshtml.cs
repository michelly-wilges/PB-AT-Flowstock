using FlowStock_Backend.Data;
using FlowStock_Backend.Models;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using System.Collections.Generic;

namespace FlowStock_Backend.Pages.Lots
{
    public class IndexModel : PageModel
    {
        private readonly ApplicationDbContext _context;
        public List<Lot> Lots { get; set; }
        public IndexModel(ApplicationDbContext context) => _context = context;

        public void OnGet()
        {
            Lots = _context.Lots.Include(l => l.Product).ToList();
        }
    }
}