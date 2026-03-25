using InventroX.Models;
using System.Linq;
using System.Web.Mvc;

namespace InventoryManagementSystem.Controllers
{
    [Authorize]
    public class HomeController : Controller
    {
        private IMSContext db = new IMSContext();

        [OutputCache(NoStore = true, Duration = 0, VaryByParam = "*")]
        public ActionResult Index()
        {
            var config = db.Configurations.FirstOrDefault();
            int threshold = config != null ? config.LowStockThreshold : 5;
            int productCount = db.Products.Count();
            decimal inventoryValue = db.Products.Any() ? db.Products.Sum(x => x.Price * x.Quantity) : 0;
            int lowStock = db.Products.Count(x => x.Quantity < threshold);

            var chartData = db.Products
                              .GroupBy(p => p.Category)
                              .Select(g => new { Name = g.Key, Count = g.Count() })
                              .ToList();

            var model = new DashboardViewModel
            {
                TotalProducts = productCount,
                TotalValue = inventoryValue,
                LowStockCount = lowStock,
                CategoryLabels = chartData.Select(x => x.Name).ToList(),
                CategoryCounts = chartData.Select(x => x.Count).ToList()
            };

            return View(model);
        }

        public ActionResult Contact()
        {
            ViewBag.Message = "Your contact page.";
            return View();
        }
    }
}