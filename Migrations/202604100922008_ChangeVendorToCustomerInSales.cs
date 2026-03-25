namespace InventroX.Migrations
{
    using System;
    using System.Data.Entity.Migrations;
    
    public partial class ChangeVendorToCustomerInSales : DbMigration
    {
        public override void Up()
        {
            AddColumn("dbo.Sales", "CustomerName", c => c.String());
            DropColumn("dbo.Sales", "VendorName");
        }
        
        public override void Down()
        {
            AddColumn("dbo.Sales", "VendorName", c => c.String());
            DropColumn("dbo.Sales", "CustomerName");
        }
    }
}
