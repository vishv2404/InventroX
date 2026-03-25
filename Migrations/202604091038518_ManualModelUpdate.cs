namespace InventroX.Migrations
{
    using System;
    using System.Data.Entity.Migrations;
    
    public partial class ManualModelUpdate : DbMigration
    {
        public override void Up()
        {
            DropForeignKey("dbo.Sales", "CustomerID", "dbo.Customers");
            DropForeignKey("dbo.Products", "VendorID", "dbo.Vendors");
            DropForeignKey("dbo.Sales", "ProductID", "dbo.Products");
            DropIndex("dbo.Sales", new[] { "ProductID" });
            DropIndex("dbo.Sales", new[] { "CustomerID" });
            DropIndex("dbo.Products", new[] { "VendorID" });
            DropColumn("dbo.Sales", "CustomerID");
            DropColumn("dbo.Products", "VendorID");
            DropTable("dbo.Customers");
        }
        
        public override void Down()
        {
            CreateTable(
                "dbo.Customers",
                c => new
                    {
                        CustomerID = c.Int(nullable: false, identity: true),
                        CustomerName = c.String(nullable: false, maxLength: 100),
                        Phone = c.String(nullable: false),
                        Email = c.String(),
                        Address = c.String(),
                        DateAdded = c.DateTime(nullable: false),
                    })
                .PrimaryKey(t => t.CustomerID);
            
            AddColumn("dbo.Products", "VendorID", c => c.Int());
            AddColumn("dbo.Sales", "CustomerID", c => c.Int());
            CreateIndex("dbo.Products", "VendorID");
            CreateIndex("dbo.Sales", "CustomerID");
            CreateIndex("dbo.Sales", "ProductID");
            AddForeignKey("dbo.Sales", "ProductID", "dbo.Products", "ProductID", cascadeDelete: true);
            AddForeignKey("dbo.Products", "VendorID", "dbo.Vendors", "VendorID");
            AddForeignKey("dbo.Sales", "CustomerID", "dbo.Customers", "CustomerID");
        }
    }
}
