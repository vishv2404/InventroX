using InventroX.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web.Mvc;

namespace InventroX.Controllers
{
    [Authorize]
    public class FinancialController : Controller
    {
        private IMSContext db = new IMSContext();

        public ActionResult Index()
        {
            var sales = db.Sales.ToList();
            var purchases = db.Purchases.ToList();
            var allDates = sales.Select(s => s.SaleDate.Date)
                                .Union(purchases.Select(p => p.PurchaseDate.Date))
                                .Distinct()
                                .OrderByDescending(d => d) 
                                .ToList();
            var report = new List<FinancialReportViewModel>();
            var months = allDates.GroupBy(d => new { d.Year, d.Month });

            foreach (var monthGroup in months)
            {
                var monthStats = new FinancialReportViewModel
                {
                    Year = monthGroup.Key.Year,
                    Month = monthGroup.Key.Month,
                    MonthName = new DateTime(monthGroup.Key.Year, monthGroup.Key.Month, 1).ToString("MMMM yyyy"),
                    DailyStats = new List<DailyRecord>()
                };

                foreach (var date in monthGroup)
                {
                    decimal daySales = sales.Where(s => s.SaleDate.Date == date).Sum(s => s.TotalAmount);
                    decimal dayCosts = purchases.Where(p => p.PurchaseDate.Date == date).Sum(p => p.TotalCost);

                    monthStats.DailyStats.Add(new DailyRecord
                    {
                        Date = date,
                        DailySales = daySales,
                        DailyPurchases = dayCosts
                    });
                }
                monthStats.TotalIncome = monthStats.DailyStats.Sum(x => x.DailySales);
                monthStats.TotalExpense = monthStats.DailyStats.Sum(x => x.DailyPurchases);

                report.Add(monthStats);
            }

            return View(report);
        }

        public void ExportFinancialReportToCSV()
        {
            var sales = db.Sales.ToList();
            var purchases = db.Purchases.ToList();

            // Get all unique dates where a transaction happened
            var allDates = sales.Select(s => s.SaleDate.Date)
                                .Union(purchases.Select(p => p.PurchaseDate.Date))
                                .Distinct()
                                .OrderByDescending(d => d)
                                .ToList();

            System.Text.StringBuilder sb = new System.Text.StringBuilder();
            sb.AppendLine("Date, Total Income (Sales), Total Expense (Purchases), Daily Profit");

            foreach (var date in allDates)
            {
                // Calculate daily totals based on the Sales and Purchases models
                decimal daySales = sales.Where(s => s.SaleDate.Date == date).Sum(s => s.TotalAmount);
                decimal dayCosts = purchases.Where(p => p.PurchaseDate.Date == date).Sum(p => p.TotalCost);
                decimal dayProfit = daySales - dayCosts;

                sb.AppendLine(string.Format("{0},{1},{2},{3}",
                    date.ToString("yyyy-MM-dd"),
                    daySales,
                    dayCosts,
                    dayProfit
                ));
            }

            Response.ClearContent();
            Response.Buffer = true;
            string fileName = "FinancialReport_" + DateTime.Now.ToString("yyyy-MM-dd") + ".csv";
            Response.AddHeader("content-disposition", "attachment; filename=" + fileName);
            Response.ContentType = "text/csv";
            Response.Output.Write(sb.ToString());
            Response.Flush();
            Response.End();
        }
    }
}