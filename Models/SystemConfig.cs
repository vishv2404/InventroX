using System.ComponentModel.DataAnnotations;

namespace InventroX.Models
{
    public class SystemConfig
    {
        [Key]
        public int ConfigID { get; set; }

        [Display(Name = "Low Stock Warning Level")]
        public int LowStockThreshold { get; set; } 

        [Display(Name = "Tax Rate (%)")]
        public decimal TaxRate { get; set; }

        [Display(Name = "Allow New User Registrations")]
        public bool AllowRegistration { get; set; }

        [Display(Name = "Maintenance Mode (Admins Only)")]
        public bool IsMaintenanceMode { get; set; }
    }
}