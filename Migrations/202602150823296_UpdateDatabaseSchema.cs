namespace InventroX.Migrations
{
    using System;
    using System.Data.Entity.Migrations;
    
    public partial class UpdateDatabaseSchema : DbMigration
    {
        public override void Up()
        {
            DropColumn("dbo.SystemConfigs", "AppName");
        }
        
        public override void Down()
        {
            AddColumn("dbo.SystemConfigs", "AppName", c => c.String());
        }
    }
}
