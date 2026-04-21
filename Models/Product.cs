using System.ComponentModel.DataAnnotations;

namespace InventroX.Models
{
    public class Product
    {
        [Key]
        public int ProductID { get; set; }

        [Required]
        [Display(Name = "Product Name")]
        public string ProductName { get; set; }

        [Required]
        public string Category { get; set; }

        [Required]
        [Display(Name = "Price ($)")]
        public decimal Price { get; set; }

        [Required]
        [Display(Name = "Quantity in Stock")]
        public int Quantity { get; set; }
        [Required]
        public int? VendorID { get; set; }
        public virtual Vendor Vendor { get; set; }
    }
}