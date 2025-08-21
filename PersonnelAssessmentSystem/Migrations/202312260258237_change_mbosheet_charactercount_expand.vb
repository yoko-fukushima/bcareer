Imports System
Imports System.Data.Entity.Migrations
Imports Microsoft.VisualBasic

Namespace Migrations
    Public Partial Class change_mbosheet_charactercount_expand
        Inherits DbMigration
    
        Public Overrides Sub Up()
            AlterColumn("dbo.目標評価", "役割", Function(c) c.String(maxLength := 120))
            AlterColumn("dbo.目標評価", "目標達成手段_手法", Function(c) c.String(maxLength := 800))
            AlterColumn("dbo.目標評価達成基準", "目標達成基準", Function(c) c.String(maxLength:=260))
        End Sub
        
        Public Overrides Sub Down()
            AlterColumn("dbo.目標評価達成基準", "目標達成基準", Function(c) c.String(maxLength := 100))
            AlterColumn("dbo.目標評価", "目標達成手段_手法", Function(c) c.String(maxLength := 400))
            AlterColumn("dbo.目標評価", "役割", Function(c) c.String(maxLength := 60))
        End Sub
    End Class
End Namespace
