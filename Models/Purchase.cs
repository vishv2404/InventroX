using System;
using System.ComponentModel.DataAnnotations;

namespace InventroX.Models
{
    public class Purchase
    {
        [Key]
        public int PurchaseID { get; set; }

        public int ProductID { get; set; }
        public string ProductName { get; set; }

        [Display(Name = "Vendor / Supplier")]
        public string VendorName { get; set; }

        [Required]
        [Display(Name = "Quantity Ordered")]
        public int QuantityOrdered { get; set; }

        [Display(Name = "Cost Per Unit")]
        public decimal CostPrice { get; set; } 

        [Display(Name = "Total Cost")]
        public decimal TotalCost { get; set; }

        public DateTime PurchaseDate { get; set; }
    }
}