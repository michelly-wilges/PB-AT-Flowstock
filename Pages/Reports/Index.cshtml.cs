using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using FlowStock_Backend.Data;
using FlowStock_Backend.Models;
using ClosedXML.Excel;
using iText.Kernel.Pdf;
using iText.Layout;
using iText.Layout.Element;

namespace FlowStock_Backend.Pages.Reports
{
    public class IndexModel : BasePageModel
    {
        private readonly ApplicationDbContext _context;

        public IndexModel(ApplicationDbContext context) => _context = context;

        [BindProperty]
        public string ReportType { get; set; } = "movements";

        [BindProperty]
        public DateTime StartDate { get; set; } = new DateTime(DateTime.Now.Year, DateTime.Now.Month, 1);

        [BindProperty]
        public DateTime EndDate { get; set; } = DateTime.Now;

        public List<StockMovement>? Movements { get; set; }
        public List<Product>? LowStockProducts { get; set; }
        public bool NoData { get; set; }

        public IActionResult OnGet()
        {
            var check = CheckLogin();
            if (check != null) return check;

            var role = HttpContext.Session.GetString("UserRole");
            if (role != "Gestor" && role != "Administrador")
                return RedirectToPage("/Index");

            return Page();
        }

        public IActionResult OnPost(string action)
        {
            var check = CheckLogin();
            if (check != null) return check;

            if (ReportType == "movements")
            {
                Movements = _context.StockMovements
                    .Include(m => m.Product)
                    .Where(m => m.Date >= StartDate && m.Date <= EndDate.AddDays(1))
                    .OrderByDescending(m => m.Date)
                    .ToList();

                if (!Movements.Any())
                {
                    NoData = true;
                    Movements = null;
                }
            }
            else if (ReportType == "lowstock")
            {
                LowStockProducts = _context.Products
                    .Where(p => p.Quantity <= p.MinimumStock)
                    .OrderBy(p => p.Quantity)
                    .ToList();

                if (!LowStockProducts.Any())
                {
                    NoData = true;
                    LowStockProducts = null;
                }
            }

            if (action == "pdf") return GeneratePdf();
            if (action == "excel") return GenerateExcel();

            return Page();
        }

        private IActionResult GeneratePdf()
        {
            using var stream = new MemoryStream();
            var writer = new PdfWriter(stream);
            var pdf = new PdfDocument(writer);
            var document = new Document(pdf);

            document.Add(new Paragraph("FlowStock Report")
                .SetFontSize(18).SetBold());
            document.Add(new Paragraph($"Generated: {DateTime.Now:dd/MM/yyyy HH:mm}")
                .SetFontSize(10));
            document.Add(new Paragraph(" "));

            if (ReportType == "movements" && Movements != null)
            {
                document.Add(new Paragraph("Stock Movements").SetFontSize(14).SetBold());
                var table = new iText.Layout.Element.Table(5).UseAllAvailableWidth();
                table.AddHeaderCell("Date");
                table.AddHeaderCell("Product");
                table.AddHeaderCell("Type");
                table.AddHeaderCell("Quantity");
                table.AddHeaderCell("Reason");

                foreach (var m in Movements)
                {
                    table.AddCell(m.Date.ToString("dd/MM/yyyy"));
                    table.AddCell(m.Product.Name);
                    table.AddCell(m.Type);
                    table.AddCell(m.Quantity.ToString());
                    table.AddCell(m.Reason ?? "—");
                }
                document.Add(table);
            }
            else if (ReportType == "lowstock" && LowStockProducts != null)
            {
                document.Add(new Paragraph("Low Stock Products").SetFontSize(14).SetBold());
                var table = new iText.Layout.Element.Table(4).UseAllAvailableWidth();
                table.AddHeaderCell("Product");
                table.AddHeaderCell("Quantity");
                table.AddHeaderCell("Minimum");
                table.AddHeaderCell("Status");

                foreach (var p in LowStockProducts)
                {
                    table.AddCell(p.Name);
                    table.AddCell(p.Quantity.ToString());
                    table.AddCell(p.MinimumStock.ToString());
                    table.AddCell(p.Quantity == 0 ? "Out of Stock" : "Low Stock");
                }
                document.Add(table);
            }

            document.Close();
            return File(stream.ToArray(), "application/pdf", "flowstock-report.pdf");
        }

        private IActionResult GenerateExcel()
        {
            using var workbook = new XLWorkbook();
            var ws = workbook.Worksheets.Add("Report");

            if (ReportType == "movements" && Movements != null)
            {
                ws.Cell(1, 1).Value = "Date";
                ws.Cell(1, 2).Value = "Product";
                ws.Cell(1, 3).Value = "Type";
                ws.Cell(1, 4).Value = "Quantity";
                ws.Cell(1, 5).Value = "Reason";

                for (int i = 0; i < Movements.Count; i++)
                {
                    var m = Movements[i];
                    ws.Cell(i + 2, 1).Value = m.Date.ToString("dd/MM/yyyy");
                    ws.Cell(i + 2, 2).Value = m.Product.Name;
                    ws.Cell(i + 2, 3).Value = m.Type;
                    ws.Cell(i + 2, 4).Value = m.Quantity;
                    ws.Cell(i + 2, 5).Value = m.Reason ?? "—";
                }
            }
            else if (ReportType == "lowstock" && LowStockProducts != null)
            {
                ws.Cell(1, 1).Value = "Product";
                ws.Cell(1, 2).Value = "Quantity";
                ws.Cell(1, 3).Value = "Minimum Stock";
                ws.Cell(1, 4).Value = "Status";

                for (int i = 0; i < LowStockProducts.Count; i++)
                {
                    var p = LowStockProducts[i];
                    ws.Cell(i + 2, 1).Value = p.Name;
                    ws.Cell(i + 2, 2).Value = p.Quantity;
                    ws.Cell(i + 2, 3).Value = p.MinimumStock;
                    ws.Cell(i + 2, 4).Value = p.Quantity == 0 ? "Out of Stock" : "Low Stock";
                }
            }

            using var stream = new MemoryStream();
            workbook.SaveAs(stream);
            return File(stream.ToArray(),
                "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet",
                "flowstock-report.xlsx");
        }
    }
}