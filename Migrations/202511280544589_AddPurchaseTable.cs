namespace InventroX.Migrations
{
    using System;
    using System.Data.Entity.Migrations;
    
    public partial class AddPurchaseTable : DbMigration
    {
        public override void Up()
        {
            CreateTable(
                "dbo.Purchases",
                c => new
                    {
                        PurchaseID = c.Int(nullable: false, identity: true),
                        ProductID = c.Int(nullable: false),
                        ProductName = c.String(),
                        VendorName = c.String(),
                        QuantityOrdered = c.Int(nullable: false),
                        CostPrice = c.Decimal(nullable: false, precision: 18, scale: 2),
                        TotalCost = c.Decimal(nullable: false, precision: 18, scale: 2),
                        PurchaseDate = c.DateTime(nullable: false),
                    })
                .PrimaryKey(t => t.PurchaseID);
            
        }
        
        public override void Down()
        {
            DropTable("dbo.Purchases");
        }
    }
}
