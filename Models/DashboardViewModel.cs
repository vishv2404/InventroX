using System.Collections.Generic;

namespace InventroX.Models
{
    public class DashboardViewModel
    {
        public int TotalProducts { get; set; }
        public decimal TotalValue { get; set; }
        public int LowStockCount { get; set; }

        public List<string> CategoryLabels { get; set; }
        public List<int> CategoryCounts { get; set; }
    }
}