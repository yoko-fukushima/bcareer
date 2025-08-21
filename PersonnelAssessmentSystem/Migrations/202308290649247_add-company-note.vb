Imports System
Imports System.Data.Entity.Migrations
Imports Microsoft.VisualBasic

Namespace Migrations
    Public Partial Class addcompanynote
        Inherits DbMigration
    
        Public Overrides Sub Up()
            AddColumn("dbo.会社", "備考1", Function(c) c.String(maxLength := 1000))
            AddColumn("dbo.会社", "備考2", Function(c) c.String(maxLength := 1000))
        End Sub
        
        Public Overrides Sub Down()
            DropColumn("dbo.会社", "備考2")
            DropColumn("dbo.会社", "備考1")
        End Sub
    End Class
End Namespace
