namespace ProjetoZero.Migrations
{
    using System;
    using System.Data.Entity.Migrations;
    
    public partial class Tbl_Livro : DbMigration
    {
        public override void Up()
        {
            CreateTable(
                "dbo.Livros",
                c => new
                    {
                        Id = c.Int(nullable: false, identity: true),
                        IdUsuario = c.Int(nullable: false),
                        TituloLivro = c.String(nullable: false, maxLength: 200),
                        Preco = c.String(nullable: false, maxLength: 10),
                        UrlImagem = c.String(nullable: false, maxLength: 500),
                        Publicado = c.DateTime(nullable: false),
                        DataAlugado = c.DateTime(nullable: false),
                        Alugado = c.Boolean(nullable: false),
                        Cliente_Id = c.Int(),
                    })
                .PrimaryKey(t => t.Id)
                .ForeignKey("dbo.Clientes", t => t.Cliente_Id)
                .Index(t => t.Cliente_Id);
            
        }
        
        public override void Down()
        {
            DropForeignKey("dbo.Livros", "Cliente_Id", "dbo.Clientes");
            DropIndex("dbo.Livros", new[] { "Cliente_Id" });
            DropTable("dbo.Livros");
        }
    }
}
