Imports System
Imports System.Data.Entity.Migrations
Imports Microsoft.VisualBasic

Namespace Migrations
    Public Partial Class addfinalcorevalueevaluation
        Inherits DbMigration
    
        Public Overrides Sub Up()
            CreateTable(
                "dbo.コアバリュー最終評価詳細",
                Function(c) New With
                    {
                        .年度評価個人設定Id = c.Int(nullable := False),
                        .コアバリューNo = c.Int(nullable := False),
                        .評価 = c.Int(nullable := False)
                    }) _
                .PrimaryKey(Function(t) New With { t.年度評価個人設定Id, t.コアバリューNo }) _
                .ForeignKey("dbo.年度評価個人設定", Function(t) t.年度評価個人設定Id, cascadeDelete := True) _
                .Index(Function(t) t.年度評価個人設定Id)
            
            AddColumn("dbo.コアバリュー評価", "差戻中", Function(c) c.Boolean(nullable := False))
            AddColumn("dbo.コアバリュー評価", "差戻コメント", Function(c) c.String(maxLength := 800))
            AddColumn("dbo.コアバリュー評価", "二次評価者コメント", Function(c) c.String(maxLength := 800))
        End Sub
        
        Public Overrides Sub Down()
            DropForeignKey("dbo.コアバリュー最終評価詳細", "年度評価個人設定Id", "dbo.年度評価個人設定")
            DropIndex("dbo.コアバリュー最終評価詳細", New String() { "年度評価個人設定Id" })
            DropColumn("dbo.コアバリュー評価", "二次評価者コメント")
            DropColumn("dbo.コアバリュー評価", "差戻コメント")
            DropColumn("dbo.コアバリュー評価", "差戻中")
            DropTable("dbo.コアバリュー最終評価詳細")
        End Sub
    End Class
End Namespace
