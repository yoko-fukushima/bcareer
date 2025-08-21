Imports System
Imports System.Data.Entity.Migrations
Imports Microsoft.VisualBasic

Namespace Migrations
    Public Partial Class add_explain_to_evaluation_grade_tables
        Inherits DbMigration
    
        Public Overrides Sub Up()
            AddColumn("dbo.評価グレードコアバリュー", "定義", Function(c) c.String(maxLength := 400))
            AddColumn("dbo.評価グレードコンピテンシー", "定義", Function(c) c.String(maxLength := 400))
            AddColumn("dbo.評価グレードコンピテンシートータル", "定義", Function(c) c.String(maxLength := 400))
            AddColumn("dbo.評価グレード目標下期", "定義", Function(c) c.String(maxLength := 400))
            AddColumn("dbo.評価グレード目標上期", "定義", Function(c) c.String(maxLength := 400))
        End Sub
        
        Public Overrides Sub Down()
            DropColumn("dbo.評価グレード目標上期", "定義")
            DropColumn("dbo.評価グレード目標下期", "定義")
            DropColumn("dbo.評価グレードコンピテンシートータル", "定義")
            DropColumn("dbo.評価グレードコンピテンシー", "定義")
            DropColumn("dbo.評価グレードコアバリュー", "定義")
        End Sub
    End Class
End Namespace
