namespace JG_FE_EP1.Migrations
{
    using System;
    using System.Data.Entity.Migrations;
    
    public partial class Inicial : DbMigration
    {
        public override void Up()
        {
            CreateTable(
                "dbo.Ataques",
                c => new
                    {
                        Id = c.Int(nullable: false, identity: true),
                        NombreAtaque = c.String(),
                        TipoAtaque = c.String(),
                        PoderBase = c.Int(nullable: false),
                        DigimonId = c.Int(nullable: false),
                    })
                .PrimaryKey(t => t.Id)
                .ForeignKey("dbo.Digimons", t => t.DigimonId, cascadeDelete: true)
                .Index(t => t.DigimonId);
            
            CreateTable(
                "dbo.Digimons",
                c => new
                    {
                        Id = c.Int(nullable: false, identity: true),
                        Nombre = c.String(),
                        Nivel = c.String(),
                        Tipo = c.String(),
                        Elemento = c.String(),
                    })
                .PrimaryKey(t => t.Id);
            
        }
        
        public override void Down()
        {
            DropForeignKey("dbo.Ataques", "DigimonId", "dbo.Digimons");
            DropIndex("dbo.Ataques", new[] { "DigimonId" });
            DropTable("dbo.Digimons");
            DropTable("dbo.Ataques");
        }
    }
}
