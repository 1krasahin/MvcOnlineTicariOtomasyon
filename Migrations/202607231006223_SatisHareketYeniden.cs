namespace StajProject.Migrations
{
    using System;
    using System.Data.Entity.Migrations;
    
    public partial class SatisHareketYeniden : DbMigration
    {
        public override void Up()
        {
            DropForeignKey("dbo.SatisHarekets", "Cariler_Cariİd", "dbo.Carilers");
            DropForeignKey("dbo.SatisHarekets", "Personel_Personelİd", "dbo.Personels");
            DropForeignKey("dbo.SatisHarekets", "Urun_Urunİd", "dbo.Uruns");
            DropIndex("dbo.SatisHarekets", new[] { "Cariler_Cariİd" });
            DropIndex("dbo.SatisHarekets", new[] { "Personel_Personelİd" });
            DropIndex("dbo.SatisHarekets", new[] { "Urun_Urunİd" });
            RenameColumn(table: "dbo.SatisHarekets", name: "Cariler_Cariİd", newName: "Cariid");
            RenameColumn(table: "dbo.SatisHarekets", name: "Personel_Personelİd", newName: "Personelid");
            RenameColumn(table: "dbo.SatisHarekets", name: "Urun_Urunİd", newName: "Urunid");
            AlterColumn("dbo.SatisHarekets", "Cariid", c => c.Int(nullable: false));
            AlterColumn("dbo.SatisHarekets", "Personelid", c => c.Int(nullable: false));
            AlterColumn("dbo.SatisHarekets", "Urunid", c => c.Int(nullable: false));
            CreateIndex("dbo.SatisHarekets", "Urunid");
            CreateIndex("dbo.SatisHarekets", "Cariid");
            CreateIndex("dbo.SatisHarekets", "Personelid");
            AddForeignKey("dbo.SatisHarekets", "Cariid", "dbo.Carilers", "Cariİd", cascadeDelete: true);
            AddForeignKey("dbo.SatisHarekets", "Personelid", "dbo.Personels", "Personelİd", cascadeDelete: true);
            AddForeignKey("dbo.SatisHarekets", "Urunid", "dbo.Uruns", "Urunİd", cascadeDelete: true);
        }
        
        public override void Down()
        {
            DropForeignKey("dbo.SatisHarekets", "Urunid", "dbo.Uruns");
            DropForeignKey("dbo.SatisHarekets", "Personelid", "dbo.Personels");
            DropForeignKey("dbo.SatisHarekets", "Cariid", "dbo.Carilers");
            DropIndex("dbo.SatisHarekets", new[] { "Personelid" });
            DropIndex("dbo.SatisHarekets", new[] { "Cariid" });
            DropIndex("dbo.SatisHarekets", new[] { "Urunid" });
            AlterColumn("dbo.SatisHarekets", "Urunid", c => c.Int());
            AlterColumn("dbo.SatisHarekets", "Personelid", c => c.Int());
            AlterColumn("dbo.SatisHarekets", "Cariid", c => c.Int());
            RenameColumn(table: "dbo.SatisHarekets", name: "Urunid", newName: "Urun_Urunİd");
            RenameColumn(table: "dbo.SatisHarekets", name: "Personelid", newName: "Personel_Personelİd");
            RenameColumn(table: "dbo.SatisHarekets", name: "Cariid", newName: "Cariler_Cariİd");
            CreateIndex("dbo.SatisHarekets", "Urun_Urunİd");
            CreateIndex("dbo.SatisHarekets", "Personel_Personelİd");
            CreateIndex("dbo.SatisHarekets", "Cariler_Cariİd");
            AddForeignKey("dbo.SatisHarekets", "Urun_Urunİd", "dbo.Uruns", "Urunİd");
            AddForeignKey("dbo.SatisHarekets", "Personel_Personelİd", "dbo.Personels", "Personelİd");
            AddForeignKey("dbo.SatisHarekets", "Cariler_Cariİd", "dbo.Carilers", "Cariİd");
        }
    }
}
