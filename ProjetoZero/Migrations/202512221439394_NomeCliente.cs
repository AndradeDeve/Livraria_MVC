namespace ProjetoZero.Migrations
{
    using System;
    using System.Data.Entity.Migrations;
    
    public partial class NomeCliente : DbMigration
    {
        public override void Up()
        {
            AddColumn("dbo.Livroes", "NomeUsuario", c => c.String());
        }
        
        public override void Down()
        {
            DropColumn("dbo.Livroes", "NomeUsuario");
        }
    }
}
