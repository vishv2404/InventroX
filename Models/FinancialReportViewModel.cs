using System;
using System.Collections.Generic;

namespace InventroX.Models
{
    public class FinancialReportViewModel
    {
        public string MonthName { get; set; }
        public int Year { get; set; }
        public int Month { get; set; }
        public decimal TotalIncome { get; set; }
        public decimal TotalExpense { get; set; }
        public decimal NetProfit { get { return TotalIncome - TotalExpense; } }
        public List<DailyRecord> DailyStats { get; set; }
    }

    public class DailyRecord
    {
        public DateTime Date { get; set; }
        public decimal DailySales { get; set; }
        public decimal DailyPurchases { get; set; }
        public decimal DailyProfit { get { return DailySales - DailyPurchases; } }
    }
}