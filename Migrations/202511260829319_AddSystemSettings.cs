namespace InventroX.Migrations
{
    using System;
    using System.Data.Entity.Migrations;
    
    public partial class AddSystemSettings : DbMigration
    {
        public override void Up()
        {
            CreateTable(
                "dbo.SystemConfigs",
                c => new
                    {
                        ConfigID = c.Int(nullable: false, identity: true),
                        LowStockThreshold = c.Int(nullable: false),
                        TaxRate = c.Decimal(nullable: false, precision: 18, scale: 2),
                        AppName = c.String(),
                        AllowRegistration = c.Boolean(nullable: false),
                    })
                .PrimaryKey(t => t.ConfigID);
            
        }
        
        public override void Down()
        {
            DropTable("dbo.SystemConfigs");
        }
    }
}
