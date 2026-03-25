namespace InventroX.Migrations
{
    using System;
    using System.Data.Entity.Migrations;
    
    public partial class CreateSalesTable : DbMigration
    {
        public override void Up()
        {
            CreateTable(
                "dbo.Sales",
                c => new
                    {
                        SaleID = c.Int(nullable: false, identity: true),
                        ProductID = c.Int(nullable: false),
                        ProductName = c.String(),
                        VendorName = c.String(),
                        QuantitySold = c.Int(nullable: false),
                        TotalAmount = c.Decimal(nullable: false, precision: 18, scale: 2),
                        SaleDate = c.DateTime(nullable: false),
                    })
                .PrimaryKey(t => t.SaleID);
            
        }
        
        public override void Down()
        {
            DropTable("dbo.Sales");
        }
    }
}
