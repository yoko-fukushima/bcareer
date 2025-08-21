Imports System
Imports System.Data.Entity.Migrations
Imports Microsoft.VisualBasic

Namespace Migrations
    Public Partial Class add_rank_to_companies_table
        Inherits DbMigration
    
        Public Overrides Sub Up()
            AddColumn("dbo.会社", "個人ランク表示フラグ", Function(c) c.Boolean(nullable:=False, defaultValue:=True))
        End Sub
        
        Public Overrides Sub Down()
            DropColumn("dbo.会社", "個人ランク表示フラグ")
        End Sub
    End Class
End Namespace
