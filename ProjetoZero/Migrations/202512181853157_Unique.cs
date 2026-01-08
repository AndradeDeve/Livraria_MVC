namespace ProjetoZero.Migrations
{
    using System;
    using System.Data.Entity.Migrations;
    
    public partial class Unique : DbMigration
    {
        public override void Up()
        {
            CreateIndex("dbo.Clientes", "Email", unique: true, name: "Email");
        }
        
        public override void Down()
        {
            DropIndex("dbo.Clientes", "Email");
        }
    }
}
