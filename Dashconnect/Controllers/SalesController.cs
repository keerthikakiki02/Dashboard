using Dashconnect.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;


namespace Dashconnect.Controllers
{
    public class SalesController : Controller
    {
        private readonly AppDbContext _context;
        private readonly ExcelExporter _excelExporter; 

        
        public SalesController(AppDbContext context, ExcelExporter excelExporter)
        {
            _context = context;
            _excelExporter = excelExporter; 
        }

        public IActionResult Index(DateTime? startDate, DateTime? endDate, List<string> categories)
        {
            var query = _context.Sales
                        .Include(s => s.Product)
                        .AsQueryable();

            if (startDate.HasValue)
                query = query.Where(s => s.SaleDate >= startDate.Value);

            if (endDate.HasValue)
                query = query.Where(s => s.SaleDate <= endDate.Value);

            if (categories != null && categories.Any())
                query = query.Where(s => categories.Contains(s.Product.Category));

            var monthlySales = query
                .AsEnumerable()
                .GroupBy(s => new { s.SaleDate.Year, s.SaleDate.Month })
                .Select(g => new
                {
                    Label = new DateTime(g.Key.Year, g.Key.Month, 1).ToString("MM-yyyy"),
                    TotalAmount = g.Sum(s => s.Quantity * s.Product.UnitPrice)
                })
                .OrderBy(x => x.Label)
                .ToList();

            ViewBag.MonthlySales = monthlySales;

            var productSales = query
                .AsEnumerable()
                .GroupBy(s => s.Product.ProductName)
                .Select(g => new
                {
                    Label = g.Key,
                    TotalAmount = g.Sum(s => s.Quantity * s.Product.UnitPrice)
                })
                .OrderByDescending(x => x.TotalAmount)
                .ToList();

            ViewBag.ProductSales = productSales;

            ViewBag.Categories = _context.Products.Select(p => p.Category).Distinct().ToList();
            ViewBag.StartDate = startDate?.ToString("yyyy-MM-dd");
            ViewBag.EndDate = endDate?.ToString("yyyy-MM-dd");
            ViewBag.SelectedCategories = categories ?? new List<string>();

            return View();
        }

        public IActionResult ExportExcel(DateTime? startDate, DateTime? endDate, List<string> categories)
        {
            var query = _context.Sales
                        .Include(s => s.Product)
                        .Include(s => s.Customer)
                        .AsQueryable();

            if (startDate.HasValue)
                query = query.Where(s => s.SaleDate >= startDate.Value);
            if (endDate.HasValue)
                query = query.Where(s => s.SaleDate <= endDate.Value);
            if (categories?.Any() == true)
                query = query.Where(s => categories.Contains(s.Product.Category));

            var salesData = query.OrderBy(s => s.SaleDate).ToList();

            var columns = new Dictionary<string, Func<Sale, object>>
            {
                { "Sale Date", s => s.SaleDate.ToString("yyyy-MM-dd") },
                { "Product", s => s.Product.ProductName },
                { "Category", s => s.Product.Category },
                { "Customer", s => s.Customer.CustomerName },
                { "Quantity", s => s.Quantity },
                { "Total Amount", s => s.TotalAmount }
            };

            
            var bytes = _excelExporter.Export(salesData, "Sales Report", columns);

            return File(bytes,
                "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet",
                $"SalesReport_{DateTime.Now:yyyyMMddHHmm}.xlsx");
        }
    }
}
