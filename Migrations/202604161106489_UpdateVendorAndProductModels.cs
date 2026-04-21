namespace InventroX.Migrations
{
    using InventroX.Models;
    using System;
    using System.Data.Entity.Migrations;
    
    public partial class UpdateVendorAndProductModels : DbMigration
    {
        public override void Up()
        {
            // 1. First, add the column as nullable so existing rows don't crash
            AddColumn("dbo.Products", "VendorID", c => c.Int());

            // 2. (Optional) If you want to assign a default vendor to existing products:
            // Sql("UPDATE dbo.Products SET VendorID = 1"); 

            // 3. Create the index and foreign key relationship
            CreateIndex("dbo.Products", "VendorID");
            AddForeignKey("dbo.Products", "VendorID", "dbo.Vendors", "VendorID", cascadeDelete: true);
        }

        public override void Down()
        {
            DropForeignKey("dbo.Products", "VendorID", "dbo.Vendors");
            DropIndex("dbo.Products", new string[]{ "VendorID" });
            DropColumn("dbo.Products", "VendorID");
        }
    }
}
