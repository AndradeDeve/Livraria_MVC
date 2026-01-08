namespace ProjetoZero.Migrations
{
    using System;
    using System.Data.Entity.Migrations;
    
    public partial class Cliente2 : DbMigration
    {
        public override void Up()
        {
            CreateTable(
                "dbo.Clientes",
                c => new
                {
                    Id = c.Int(nullable: false, identity: true),
                    Name = c.String(nullable: false, maxLength: 100),
                    Email = c.String(nullable: false, maxLength: 100),
                    Senha = c.String(nullable: false, maxLength: 20),
                    Ativo = c.Boolean(nullable: false),
                    Tipo = c.String(nullable: false),
                    DataCadastro = c.DateTime(nullable: false),
                    UltimoAcesso = c.DateTime(nullable: false),
                })
                .PrimaryKey(t => t.Id);
            AlterColumn("dbo.Livros", "DataAlugado", c => c.DateTime());

        }

        public override void Down()
        {
            DropTable("dbo.Clientes");
            AlterColumn("dbo.Livros", "DataAlugado", c => c.DateTime(nullable: false));
        }
       
    }
}
