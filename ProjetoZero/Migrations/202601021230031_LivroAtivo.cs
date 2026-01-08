namespace ProjetoZero.Migrations
{
    using System;
    using System.Data.Entity.Migrations;
    
    public partial class LivroAtivo : DbMigration
    {
        public override void Up()
        {
            AddColumn("dbo.Livroes", "Ativo", c => c.Boolean(nullable: false));
        }
        
        public override void Down()
        {
            DropColumn("dbo.Livroes", "Ativo");
        }
    }
}
