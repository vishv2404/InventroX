using System.ComponentModel.DataAnnotations;

namespace InventroX.Models
{
    public class Vendor
    {
        [Key]
        public int VendorID { get; set; }

        [Required]
        [Display(Name = "Vendor / Company Name")]
        public string VendorName { get; set; }

        [Display(Name = "Contact Person")]
        public string ContactPerson { get; set; }

        [Required(ErrorMessage = "Phone number is required")]
        [Display(Name = "Phone Number")]
        [RegularExpression(@"^\d{10}$", ErrorMessage = "Please enter exactly 10 digits.")]
        [DataType(DataType.PhoneNumber)]
        public string Phone { get; set; }

        [DataType(DataType.EmailAddress)]
        public string Email { get; set; }

        public string Address { get; set; }
    }
}