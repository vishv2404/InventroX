using InventroX.Models;
using System;
using System.Linq;
using System.Web.Mvc;

namespace InventoryManagementSystem.Controllers
{
    [Authorize]
    public class SalesController : Controller
    {
        private IMSContext db = new IMSContext();
        public ActionResult Index()
        {
            string currentUsername = User.Identity.Name;
            bool isAdmin = db.Users.Any(u => u.Username == currentUsername && u.Role == "Admin");

            ViewBag.IsAdmin = isAdmin;

            var history = db.Sales.OrderByDescending(x => x.SaleDate).ToList();
            return View(history);
        }

        public void ExportSales()
        {
            var sales = db.Sales.OrderByDescending(x => x.SaleDate).ToList();
            System.Text.StringBuilder sb = new System.Text.StringBuilder();

            sb.AppendLine("Date, Sold By, Product Name, Vendor, Quantity, Total Amount");

            foreach (var item in sales)
            {
                sb.AppendLine(string.Format("{0},{1},{2},{3},{4},{5}",
                    item.SaleDate.ToString("yyyy-MM-dd HH:mm"),
                    item.SoldBy,
                    item.ProductName.Replace(",", " "),
                    item.CustomerName,
                    item.QuantitySold,
                    item.TotalAmount
                ));
            }

            string fileName = "SalesReport_" + DateTime.Now.ToString("yyyy-MM-dd") + ".csv";
            Response.ClearContent();
            Response.AddHeader("content-disposition", "attachment; filename=" + fileName);
            Response.ContentType = "text/csv";
            Response.Output.Write(sb.ToString());
            Response.Flush();
            Response.End();
        }
    }
}