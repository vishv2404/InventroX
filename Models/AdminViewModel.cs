using InventroX.Models;
using System.Collections.Generic;

namespace InventroX.Models
{
    public class AdminViewModel
    {
        public int TotalUsers { get; set; }
        public int TotalProducts { get; set; }
        public decimal TotalValue { get; set; }
        public List<User> UsersList { get; set; }
    }
}