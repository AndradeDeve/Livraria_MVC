namespace ProjetoZero.Migrations
{
    using System;
    using System.Data.Entity.Migrations;
    
    public partial class desc : DbMigration
    {
        public override void Up()
        {
            AddColumn("dbo.Livroes", "Descricao", c => c.String(maxLength: 300));
        }
        
        public override void Down()
        {
            DropColumn("dbo.Livroes", "Descricao");
        }
    }
}
