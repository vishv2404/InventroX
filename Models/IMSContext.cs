using InventroX.Models;
using System.Collections.Generic;
using System.Data.Entity;

namespace InventroX.Models
{
    public class IMSContext : DbContext
    {
        public IMSContext() : base("IMSContext") { }

        public DbSet<User> Users { get; set; }

        public DbSet<Product> Products { get; set; }

        public DbSet<SystemConfig> Configurations { get; set; }

        public DbSet<Vendor> Vendors { get; set; }

        public DbSet<Sale> Sales { get; set; }

        public DbSet<Purchase> Purchases { get; set; }

        public DbSet<Customer> Customers { get; set; }
    }
}