namespace ProjetoZero.Migrations
{
    using System;
    using System.Data.Entity.Migrations;
    
    public partial class IdUser : DbMigration
    {
        public override void Up()
        {
            AlterColumn("dbo.Livros", "IdUsuario", c => c.Int());
        }
        
        public override void Down()
        {
            AlterColumn("dbo.Livros", "IdUsuario", c => c.Int(nullable: false));
        }
    }
}
