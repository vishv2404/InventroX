namespace InventroX.Migrations
{
    using System;
    using System.Data.Entity.Migrations;
    
    public partial class AddCustomerTable1 : DbMigration
    {
        public override void Up()
        {
            AddColumn("dbo.Customers", "CustomerName", c => c.String(nullable: false, maxLength: 100));
            AddColumn("dbo.Customers", "Phone", c => c.String(nullable: false));
            DropColumn("dbo.Customers", "FullName");
            DropColumn("dbo.Customers", "PhoneNumber");
        }
        
        public override void Down()
        {
            AddColumn("dbo.Customers", "PhoneNumber", c => c.String(nullable: false));
            AddColumn("dbo.Customers", "FullName", c => c.String(nullable: false));
            DropColumn("dbo.Customers", "Phone");
            DropColumn("dbo.Customers", "CustomerName");
        }
    }
}
