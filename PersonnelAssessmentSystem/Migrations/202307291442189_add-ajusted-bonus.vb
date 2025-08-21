Imports System
Imports System.Data.Entity.Migrations
Imports Microsoft.VisualBasic

Namespace Migrations
    Public Partial Class addajustedbonus
        Inherits DbMigration
    
        Public Overrides Sub Up()
            AddColumn("dbo.年度評価個人設定", "調整賞与1", Function(c) c.Int(nullable := False))
            AddColumn("dbo.年度評価個人設定", "調整賞与2", Function(c) c.Int(nullable := False))
        End Sub
        
        Public Overrides Sub Down()
            DropColumn("dbo.年度評価個人設定", "調整賞与2")
            DropColumn("dbo.年度評価個人設定", "調整賞与1")
        End Sub
    End Class
End Namespace
