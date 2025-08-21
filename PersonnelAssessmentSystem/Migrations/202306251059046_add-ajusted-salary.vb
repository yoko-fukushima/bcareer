Imports System
Imports System.Data.Entity.Migrations
Imports Microsoft.VisualBasic

Namespace Migrations
    Public Partial Class addajustedsalary
        Inherits DbMigration
    
        Public Overrides Sub Up()
            AddColumn("dbo.年度評価個人設定", "調整給利用フラグ", Function(c) c.Boolean(nullable := False))
            AddColumn("dbo.年度評価個人設定", "調整給額", Function(c) c.Int(nullable := False))
        End Sub
        
        Public Overrides Sub Down()
            DropColumn("dbo.年度評価個人設定", "調整給額")
            DropColumn("dbo.年度評価個人設定", "調整給利用フラグ")
        End Sub
    End Class
End Namespace
