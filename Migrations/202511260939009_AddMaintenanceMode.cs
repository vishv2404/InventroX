namespace InventroX.Migrations
{
    using System;
    using System.Data.Entity.Migrations;
    
    public partial class AddMaintenanceMode : DbMigration
    {
        public override void Up()
        {
            AddColumn("dbo.SystemConfigs", "IsMaintenanceMode", c => c.Boolean(nullable: false));
        }
        
        public override void Down()
        {
            DropColumn("dbo.SystemConfigs", "IsMaintenanceMode");
        }
    }
}
