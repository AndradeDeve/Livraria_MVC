namespace ProjetoZero.Migrations
{
    using System;
    using System.Data.Entity.Migrations;
    
    public partial class sla : DbMigration
    {
        public override void Up()
        {
            AlterColumn("dbo.Livroes", "Descricao", c => c.String(maxLength: 500));
        }
        
        public override void Down()
        {
            AlterColumn("dbo.Livroes", "Descricao", c => c.String(maxLength: 300));
        }
    }
}
