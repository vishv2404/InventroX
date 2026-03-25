using static System.Data.Entity.Infrastructure.Design.Executor;
namespace InventroX.Migrations
{
    using System;
    using System.Data.Entity.Migrations;
    
    public partial class AddTaxToSale : DbMigration
    {
        public override void Up()
        {
            AddColumn("dbo.Sales", "TaxAmount", c => c.Decimal(nullable: false, precision: 18, scale: 2));
        }
        
        public override void Down()
        {
            DropColumn("dbo.Sales", "TaxAmount");
        }
    }
}
