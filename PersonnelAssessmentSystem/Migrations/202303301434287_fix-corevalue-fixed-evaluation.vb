Imports System
Imports System.Data.Entity.Migrations
Imports Microsoft.VisualBasic

Namespace Migrations
    Public Partial Class fixcorevaluefixedevaluation
        Inherits DbMigration
    
        Public Overrides Sub Up()
            DropForeignKey("dbo.年度評価個人設定", "コアバリュー評価者1SEQ", "dbo.AspNetUsers")
            DropForeignKey("dbo.年度評価個人設定", "コアバリュー評価者2SEQ", "dbo.AspNetUsers")
            DropForeignKey("dbo.年度評価個人設定", "コアバリュー評価者3SEQ", "dbo.AspNetUsers")
            DropForeignKey("dbo.年度評価個人設定", "コアバリュー評価者4SEQ", "dbo.AspNetUsers")
            DropForeignKey("dbo.年度評価個人設定", "コアバリュー評価者5SEQ", "dbo.AspNetUsers")
            DropIndex("dbo.年度評価個人設定", New String() { "コアバリュー評価者1SEQ" })
            DropIndex("dbo.年度評価個人設定", New String() { "コアバリュー評価者2SEQ" })
            DropIndex("dbo.年度評価個人設定", New String() { "コアバリュー評価者3SEQ" })
            DropIndex("dbo.年度評価個人設定", New String() { "コアバリュー評価者4SEQ" })
            DropIndex("dbo.年度評価個人設定", New String() { "コアバリュー評価者5SEQ" })
            AddColumn("dbo.コアバリュー最終評価詳細", "一次評価者評価", Function(c) c.Int(nullable := False))
            AddColumn("dbo.コアバリュー最終評価詳細", "二次評価者評価", Function(c) c.Int(nullable := False))
            AddColumn("dbo.コアバリュー評価", "本人コメント", Function(c) c.String(maxLength := 800))
            AddColumn("dbo.コアバリュー評価", "一次評価者差戻コメント", Function(c) c.String(maxLength := 800))
            AddColumn("dbo.コアバリュー評価", "二次評価者差戻コメント", Function(c) c.String(maxLength := 800))
            AddColumn("dbo.コアバリュー評価", "一次評価者コメント", Function(c) c.String(maxLength := 800))
            AddColumn("dbo.年度評価個人進捗", "コアバリュー評価_1次差戻", Function(c) c.Boolean(nullable := False))
            AddColumn("dbo.年度評価個人進捗", "コアバリュー評価_2次差戻", Function(c) c.Boolean(nullable := False))
            DropColumn("dbo.キャリアパス", "固定評価人数")
            DropColumn("dbo.年度評価個人設定", "コアバリュー評価者1SEQ")
            DropColumn("dbo.年度評価個人設定", "コアバリュー評価者2SEQ")
            DropColumn("dbo.年度評価個人設定", "コアバリュー評価者3SEQ")
            DropColumn("dbo.年度評価個人設定", "コアバリュー評価者4SEQ")
            DropColumn("dbo.年度評価個人設定", "コアバリュー評価者5SEQ")
            DropColumn("dbo.コアバリュー最終評価詳細", "評価")
            DropColumn("dbo.コアバリュー評価", "差戻中")
            DropColumn("dbo.コアバリュー評価", "差戻コメント")
        End Sub
        
        Public Overrides Sub Down()
            AddColumn("dbo.コアバリュー評価", "差戻コメント", Function(c) c.String(maxLength := 800))
            AddColumn("dbo.コアバリュー評価", "差戻中", Function(c) c.Boolean(nullable := False))
            AddColumn("dbo.コアバリュー最終評価詳細", "評価", Function(c) c.Int(nullable := False))
            AddColumn("dbo.年度評価個人設定", "コアバリュー評価者5SEQ", Function(c) c.Int())
            AddColumn("dbo.年度評価個人設定", "コアバリュー評価者4SEQ", Function(c) c.Int())
            AddColumn("dbo.年度評価個人設定", "コアバリュー評価者3SEQ", Function(c) c.Int())
            AddColumn("dbo.年度評価個人設定", "コアバリュー評価者2SEQ", Function(c) c.Int())
            AddColumn("dbo.年度評価個人設定", "コアバリュー評価者1SEQ", Function(c) c.Int())
            AddColumn("dbo.キャリアパス", "固定評価人数", Function(c) c.Int(nullable := False))
            DropColumn("dbo.年度評価個人進捗", "コアバリュー評価_2次差戻")
            DropColumn("dbo.年度評価個人進捗", "コアバリュー評価_1次差戻")
            DropColumn("dbo.コアバリュー評価", "一次評価者コメント")
            DropColumn("dbo.コアバリュー評価", "二次評価者差戻コメント")
            DropColumn("dbo.コアバリュー評価", "一次評価者差戻コメント")
            DropColumn("dbo.コアバリュー評価", "本人コメント")
            DropColumn("dbo.コアバリュー最終評価詳細", "二次評価者評価")
            DropColumn("dbo.コアバリュー最終評価詳細", "一次評価者評価")
            CreateIndex("dbo.年度評価個人設定", "コアバリュー評価者5SEQ")
            CreateIndex("dbo.年度評価個人設定", "コアバリュー評価者4SEQ")
            CreateIndex("dbo.年度評価個人設定", "コアバリュー評価者3SEQ")
            CreateIndex("dbo.年度評価個人設定", "コアバリュー評価者2SEQ")
            CreateIndex("dbo.年度評価個人設定", "コアバリュー評価者1SEQ")
            AddForeignKey("dbo.年度評価個人設定", "コアバリュー評価者5SEQ", "dbo.AspNetUsers", "Id")
            AddForeignKey("dbo.年度評価個人設定", "コアバリュー評価者4SEQ", "dbo.AspNetUsers", "Id")
            AddForeignKey("dbo.年度評価個人設定", "コアバリュー評価者3SEQ", "dbo.AspNetUsers", "Id")
            AddForeignKey("dbo.年度評価個人設定", "コアバリュー評価者2SEQ", "dbo.AspNetUsers", "Id")
            AddForeignKey("dbo.年度評価個人設定", "コアバリュー評価者1SEQ", "dbo.AspNetUsers", "Id")
        End Sub
    End Class
End Namespace
