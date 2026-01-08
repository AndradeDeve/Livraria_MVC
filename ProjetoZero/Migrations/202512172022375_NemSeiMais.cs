namespace ProjetoZero.Migrations
{
    using System;
    using System.Data.Entity.Migrations;
    
    public partial class NemSeiMais : DbMigration
    {
        public override void Up()
        {
            AlterColumn("dbo.Clientes", "Name", c => c.String(nullable: false));
            AlterColumn("dbo.Clientes", "Email", c => c.String(nullable: false));
            AlterColumn("dbo.Clientes", "Senha", c => c.String(nullable: false));
        }
        
        public override void Down()
        {
            AlterColumn("dbo.Clientes", "Senha", c => c.String(nullable: false, maxLength: 20));
            AlterColumn("dbo.Clientes", "Email", c => c.String(nullable: false, maxLength: 100));
            AlterColumn("dbo.Clientes", "Name", c => c.String(nullable: false, maxLength: 100));
        }
    }
}
