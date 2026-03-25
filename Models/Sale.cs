using System;
using System.ComponentModel.DataAnnotations;

namespace InventroX.Models
{
    public class Sale
    {
        [Key]
        public int SaleID { get; set; }
        public int ProductID { get; set; }
        public string ProductName { get; set; }

        [Display(Name = "Customer Name")]
        public string CustomerName { get; set; }

        public string SoldBy { get; set; }
        public int QuantitySold { get; set; }

        [Display(Name = "Tax Collected")]
        public decimal TaxAmount { get; set; }

        public decimal TotalAmount { get; set; }
        public DateTime SaleDate { get; set; }
    }
}