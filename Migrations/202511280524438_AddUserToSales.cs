namespace InventroX.Migrations
{
    using System;
    using System.Data.Entity.Migrations;
    
    public partial class AddUserToSales : DbMigration
    {
        public override void Up()
        {
            AddColumn("dbo.Sales", "SoldBy", c => c.String());
        }
        
        public override void Down()
        {
            DropColumn("dbo.Sales", "SoldBy");
        }
    }
}
