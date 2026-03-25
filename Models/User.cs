using System.ComponentModel.DataAnnotations;

namespace InventroX.Models
{
    public class User
    {
        [Key]
        public int UserID { get; set; }

        [Required(ErrorMessage = "Username is required")]
        public string Username { get; set; }

        [Required(ErrorMessage = "Password is required")]
        [DataType(DataType.Password)]
        public string Password { get; set; }

        public string Email { get; set; }
        public string Role { get; set; } = "User";
    }
}